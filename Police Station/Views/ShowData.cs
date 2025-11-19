using iTextSharp.text;
using Microsoft.EntityFrameworkCore;
using Police_Station.Data;
using Police_Station.Models;
using Police_Station.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.Drawing;


namespace Police_Station.Views
{
    public partial class ShowData : UserControl
    {
        private const int DOWNLOAD_COLUMN = 13;
        private const int DELETE_COLUMN = 14;
        private const int ID_COLUMN = 1;

        // Pagination settings
        private int pageSize = 50; // Increased from 20 for better performance
        private int currentPage = 1;
        private int totalRecords = 0;
        private int totalPages = 0;
        private string currentSearchTerm = string.Empty;
        private bool isSearchMode = false;

        private string currentSearchAddress = string.Empty;
        private string currentSearchCaseCount = string.Empty;
        private string currentSearchCaseType = string.Empty;
        private string currentSearchInventoryNumber = string.Empty;

        public string CurrentSearchType { get; set; } = "";



        public string Category { get; private set; }

        // Events for pagination
        public event EventHandler PaginationChanged;

        public ShowData()
        {
            InitializeComponent();
            InitializePagination();
            SetupDataGridView();
        }

        private void InitializePagination()
        {
            UpdatePaginationButtons();
            UpdatePageInfo();

            // Wire up pagination button events
            if (guna2Button1 != null) // Next button
                guna2Button1.Click += async (s, e) => await NextPageAsync();

            if (guna2Button2 != null) // Previous button
                guna2Button2.Click += async (s, e) => await PreviousPageAsync();
        }

        private void SetupDataGridView()
        {
            if (data != null)
            {
                data.AllowUserToAddRows = false;
                data.ReadOnly = true;
                data.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                data.MultiSelect = false;
            }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams handle = base.CreateParams;
                handle.ExStyle |= 0x02000000; 
                return handle;
            }
        }

        #region Pagination Methods

        public async Task NextPageAsync()
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                await LoadDataAsync();
                OnPaginationChanged();
            }
        }

        public async Task PreviousPageAsync()
        {
            if (currentPage > 1)
            {
                currentPage--;
                await LoadDataAsync();
                OnPaginationChanged();
            }
        }

        public async Task GoToPageAsync(int pageNumber)
        {
            if (pageNumber >= 1 && pageNumber <= totalPages && pageNumber != currentPage)
            {
                currentPage = pageNumber;
                await LoadDataAsync();
                OnPaginationChanged();
            }
        }

        public async Task FirstPageAsync()
        {
            if (currentPage != 1)
            {
                currentPage = 1;
                await LoadDataAsync();
                OnPaginationChanged();
            }
        }

        public async Task LastPageAsync()
        {
            if (currentPage != totalPages && totalPages > 0)
            {
                currentPage = totalPages;
                await LoadDataAsync();
                OnPaginationChanged();
            }
        }

        private void OnPaginationChanged()
        {
            UpdatePaginationButtons();
            UpdatePageInfo();
            PaginationChanged?.Invoke(this, EventArgs.Empty);
        }

        private void UpdatePaginationButtons()
        {
            if (guna2Button2 != null) // Previous button
            {
                guna2Button2.Enabled = currentPage > 1;
                guna2Button2.FillColor = guna2Button2.Enabled
                    ? System.Drawing.Color.FromArgb(0, 34, 104)
                    : System.Drawing.Color.Gray;
            }

            if (guna2Button1 != null) // Next button
            {
                guna2Button1.Enabled = currentPage < totalPages;
                guna2Button1.FillColor = guna2Button1.Enabled
                    ? System.Drawing.Color.FromArgb(0, 34, 104)
                    : System.Drawing.Color.Gray;
            }
        }

        private void UpdatePageInfo()
        {
            if (lblPageInfo != null)
            {
                if (totalPages == 0)
                {
                    lblPageInfo.Text = "لا توجد بيانات";
                }
                else
                {
                    var modeText = isSearchMode ? " (بحث)" : "";
                    lblPageInfo.Text = $"صفحة {currentPage} من {totalPages} (المجموع: {totalRecords}){modeText}";
                }
            }
        }

        public void SetPageSize(int newPageSize)
        {
            if (newPageSize > 0 && newPageSize != pageSize)
            {
                pageSize = newPageSize;
                currentPage = 1; // Reset to first page
                _ = LoadDataAsync(); // Reload data with new page size
            }
        }

        #endregion

        #region Data Loading Methods

        public async void LoadPage(string item)
        {
            label1.Text = item;
            Category = item;
            currentPage = 1;
            isSearchMode = false;
            currentSearchTerm = string.Empty;
            currentSearchAddress = string.Empty;
            currentSearchCaseCount = string.Empty;
            currentSearchInventoryNumber = string.Empty;

            CurrentSearchType = string.Empty;


            HidePrintButton();
            if (!string.IsNullOrEmpty(Category))
                await LoadDataAsync();
        }

        public async Task LoadDataAsync(string searchAddress = "", string searchCaseCount = "", string caseType = "", string inventoryNumber = "")
        {
            try
            {
                searchAddress = string.IsNullOrWhiteSpace(searchAddress) ? currentSearchAddress : searchAddress;
                searchCaseCount = string.IsNullOrWhiteSpace(searchCaseCount) ? currentSearchCaseCount : searchCaseCount;
                caseType = string.IsNullOrWhiteSpace(caseType) ? currentSearchCaseType : caseType;
                inventoryNumber = string.IsNullOrWhiteSpace(inventoryNumber) ? currentSearchInventoryNumber : inventoryNumber; // NEW

                data.Enabled = false;
                guna2Panel1.Visible = true;

                using (var context = new AppDbContext())
                {
                    IQueryable<Cases> query = BuildBaseQuery(context, searchAddress, searchCaseCount, caseType, inventoryNumber);

                    totalRecords = await query.CountAsync();
                    totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                    if (currentPage > totalPages && totalPages > 0)
                        currentPage = totalPages;

                    var cases = await query
                        .Skip((currentPage - 1) * pageSize)
                        .Take(pageSize)
                        .AsNoTracking()
                        .ToListAsync();

                    PopulateDataGrid(cases);
                    OnPaginationChanged();
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
            catch (Exception err)
            {
                MessageBox.Show($"حدث خطأ: {err.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                data.Enabled = true;
            }
        }


    //    private IQueryable<Cases> BuildBaseQuery(
    //AppDbContext context,
    //string searchAddress = "",
    //string searchCaseCount = "",
    //string caseType = "",
    //string caseNumber = "")
    //    {
    //        var excludedCategories = new List<string>
    //{
    //    "الجنايات الاقتصادية", "جزئي", "مستأنف", "الغرامات الجزئية",
    //    "الغرامات الاستئنافية", "الجنايات", "الجنايات السايرة",
    //    "احكام الاحداث", "أحداث مستأنف", "جنح أ.د.ط", "احكام الاسرة",
    //    "الضبط والاحضار", "جنايات عسكرية", "الجنود الهاربين",
    //    "الاحكام الاقتصادية", "المطالبات", "المخالفات", "النقض",
    //    "جنايات الاحداث", "غرامات ا.د.ط"
    //};

    //        IQueryable<Cases> query = context.Cases.Where(x => x.IsActive);

    //        // 🎯 Step 1: Find matching names per condition
    //        List<List<string>> nameGroups = new();

    //        // 🔹 Case Number
    //        if (!string.IsNullOrWhiteSpace(caseNumber))
    //        {
    //            var names = context.Cases
    //                .Where(c => c.IsActive && c.InventoryNum == caseNumber)
    //                .Select(c => c.NormalizedName)
    //                .Distinct()
    //                .ToList();

    //            if (names.Any())
    //                nameGroups.Add(names);
    //        }

    //        // 🔹 Name / SSN
    //        if (isSearchMode && !string.IsNullOrWhiteSpace(currentSearchTerm))
    //        {
    //            var normalizedSearch = NormalizeArabic(currentSearchTerm).ToLower();
    //            var names = context.Cases
    //                .Where(c => c.IsActive &&
    //                    (
    //                        (!string.IsNullOrEmpty(c.NormalizedName) && c.NormalizedName.Contains(normalizedSearch)) ||
    //                        (!string.IsNullOrEmpty(c.SSN) && c.SSN.Contains(currentSearchTerm))
    //                    ))
    //                .Select(c => c.NormalizedName)
    //                .Distinct()
    //                .ToList();

    //            if (names.Any())
    //                nameGroups.Add(names);
    //        }

    //        // 🔹 Address
    //        if (!string.IsNullOrWhiteSpace(searchAddress))
    //        {
    //            var normalizedAddress = NormalizeArabic(searchAddress).ToLower();
    //            var names = context.Cases
    //                .Where(c => c.IsActive &&
    //                    !string.IsNullOrEmpty(c.NormalizedAddress) &&
    //                    c.NormalizedAddress.Contains(normalizedAddress))
    //                .Select(c => c.NormalizedName)
    //                .Distinct()
    //                .ToList();

    //            if (names.Any())
    //                nameGroups.Add(names);
    //        }

    //        // 🔹 Determine case type
    //        string targetType = null;
    //        bool isOtherCategory = false;

    //        if (!string.IsNullOrEmpty(caseType))
    //        {
    //            if (caseType == "أخرى")
    //                isOtherCategory = true;
    //            else
    //                targetType = caseType;
    //        }
    //        else if (!isSearchMode && !string.IsNullOrEmpty(Category))
    //        {
    //            if (Category == "أخرى")
    //                isOtherCategory = true;
    //            else
    //                targetType = Category;
    //        }

    //        // 🔹 Case Count filter
    //        if (!string.IsNullOrWhiteSpace(searchCaseCount) && int.TryParse(searchCaseCount, out int caseCount))
    //        {
    //            List<string> validNames;

    //            if (!string.IsNullOrEmpty(targetType))
    //            {
    //                validNames = context.Cases
    //                    .Where(x => x.IsActive && x.Type == targetType)
    //                    .GroupBy(x => x.NormalizedName)
    //                    .Where(g => g.Count() >= caseCount)
    //                    .Select(g => g.Key)
    //                    .ToList();
    //            }
    //            else if (isOtherCategory)
    //            {
    //                validNames = context.Cases
    //                    .Where(x => x.IsActive && !excludedCategories.Contains(x.Type))
    //                    .GroupBy(x => x.NormalizedName)
    //                    .Where(g => g.Count() >= caseCount)
    //                    .Select(g => g.Key)
    //                    .ToList();
    //            }
    //            else
    //            {
    //                validNames = context.Cases
    //                    .Where(x => x.IsActive)
    //                    .GroupBy(x => x.NormalizedName)
    //                    .Where(g => g.Count() >= caseCount)
    //                    .Select(g => g.Key)
    //                    .ToList();
    //            }

    //            if (validNames.Any())
    //                nameGroups.Add(validNames);
    //        }

    //        // 🎯 Step 2: Intersect all matching name lists (AND logic)
    //        List<string> finalNames = null;

    //        if (nameGroups.Any())
    //        {
    //            finalNames = nameGroups
    //                .Skip(1)
    //                .Aggregate(
    //                    new HashSet<string>(nameGroups.First()),
    //                    (acc, next) => { acc.IntersectWith(next); return acc; })
    //                .ToList();

    //            if (!finalNames.Any())
    //                return query.Where(c => false); // No match at all
    //            else
    //                query = query.Where(c => finalNames.Contains(c.NormalizedName));
    //        }

    //        // 🎯 Step 3: Apply final case type filter (if any)
    //        bool shouldApplyTypeFilter = !string.IsNullOrWhiteSpace(caseType) ||
    //                                      (!isSearchMode && !string.IsNullOrEmpty(Category));

    //        if (shouldApplyTypeFilter)
    //        {
    //            if (isOtherCategory)
    //                query = query.Where(x => !excludedCategories.Contains(x.Type));
    //            else if (!string.IsNullOrEmpty(targetType))
    //                query = query.Where(x => x.Type == targetType);
    //        }

    //        return query.OrderBy(c => c.NormalizedName);
    //    }


        private IQueryable<Cases> BuildBaseQuery(AppDbContext context, string searchAddress = "", string searchCaseCount = "", string caseType = "", string caseNumber = "")
        {
            var excludedCategories = new List<string>
    {
        "الجنايات الاقتصادية", "جزئي", "مستأنف", "الغرامات الجزئية",
        "الغرامات الاستئنافية", "الجنايات", "الجنايات السايرة",
        "احكام الاحداث", "أحداث مستأنف", "جنح أ.د.ط", "احكام الاسرة",
        "الضبط والاحضار", "جنايات عسكرية", "الجنود الهاربين",
        "الاحكام الاقتصادية", "المطالبات", "المخالفات", "النقض",
        "جنايات الاحداث", "غرامات ا.د.ط"
    };

            IQueryable<Cases> query = context.Cases.Where(x => x.IsActive);

            // 1️⃣ البحث برقم الحصر (InventoryNum)
            if (!string.IsNullOrWhiteSpace(caseNumber))
            {
                query = query.Where(c => c.InventoryNum == caseNumber);
                return query;
            }

            // 2️⃣ البحث بالاسم أو الرقم القومي
            if (isSearchMode && !string.IsNullOrWhiteSpace(currentSearchTerm))
            {
                var normalizedSearch = NormalizeArabic(currentSearchTerm).ToLower();
                query = query.Where(c =>
                                (!string.IsNullOrEmpty(c.NormalizedName) &&
                                 c.NormalizedName.Contains(normalizedSearch)) ||
                                (!string.IsNullOrEmpty(c.SSN) &&
                                 c.SSN.Contains(currentSearchTerm))
                            )
                            .OrderBy(c =>
                                c.NormalizedName != null && c.NormalizedName.StartsWith(normalizedSearch) ? 0 :
                                c.NormalizedName != null && c.NormalizedName.Contains(normalizedSearch) ? 1 :
                                2
                            )
                            .ThenBy(c => c.NormalizedName);
            }

            // 3️⃣ البحث بالعنوان
            if (!string.IsNullOrWhiteSpace(searchAddress))
            {
                var normalizedAddress = NormalizeArabic(searchAddress).ToLower();
                query = query.Where(c =>
                    !string.IsNullOrEmpty(c.NormalizedAddress) &&
                    c.NormalizedAddress.Contains(normalizedAddress)
                );
            }

            // 4️⃣ تحديد نوع القضية المطلوب
            string targetType = null;
            bool isOtherCategory = false;

            if (!string.IsNullOrEmpty(caseType))
            {
                if (caseType == "أخرى")
                {
                    isOtherCategory = true;
                }
                else
                {
                    targetType = caseType;
                }
            }
            else if (!isSearchMode && !string.IsNullOrEmpty(Category))
            {
                if (Category == "أخرى")
                {
                    isOtherCategory = true;
                }
                else
                {
                    targetType = Category;
                }
            }

            // 6️⃣ ✨ البحث بعدد القضايا - COMPLETELY REWRITTEN
            if (!string.IsNullOrWhiteSpace(searchCaseCount) && int.TryParse(searchCaseCount, out int caseCount))
            {
                // ⚠️ CRITICAL: نحتاج إلى استخراج الأسماء الصحيحة أولاً ثم التصفية
                // لا يمكن استخدام IQueryable.Contains مع GroupBy لأنه لا يترجم بشكل صحيح

                List<string> validNames;

                // حالة 1️⃣: إذا تم تحديد نوع معين → عد القضايا من هذا النوع فقط
                if (!string.IsNullOrEmpty(targetType))
                {
                    validNames = context.Cases
                        .Where(x => x.IsActive && x.Type == targetType)
                        .GroupBy(x => x.NormalizedName)
                        .Select(g => new { Name = g.Key, Count = g.Count() })
                        .Where(x => x.Count >= caseCount)
                        .Select(x => x.Name)
                        .ToList();
                }
                // حالة 2️⃣: إذا كان "أخرى"
                else if (isOtherCategory)
                {
                    validNames = context.Cases
                        .Where(x => x.IsActive && !excludedCategories.Contains(x.Type))
                        .GroupBy(x => x.NormalizedName)
                        .Select(g => new { Name = g.Key, Count = g.Count() })
                        .Where(x => x.Count >= caseCount)
                        .Select(x => x.Name)
                        .ToList();
                }
                // حالة 3️⃣: إذا لم يتم تحديد نوع → عد جميع القضايا (أي نوع)
                else
                {
                    validNames = context.Cases
                        .Where(x => x.IsActive)
                        .GroupBy(x => x.NormalizedName)
                        .Select(g => new { Name = g.Key, Count = g.Count() })
                        .Where(x => x.Count >= caseCount)
                        .Select(x => x.Name)
                        .ToList();
                }

                System.Diagnostics.Debug.WriteLine($"Found {validNames.Count} people with >= {caseCount} cases");

                if (validNames.Any())
                {
                    query = query.Where(c => validNames.Contains(c.NormalizedName));
                }
                else
                {
                    // إذا لم يوجد أي شخص يطابق، نرجع query فارغة
                    query = query.Where(c => false);
                }
            }

            // 5️⃣ تطبيق فلتر النوع (للعرض فقط)
            // ⚠️ IMPORTANT: إذا كنا في وضع البحث ولم يتم تحديد نوع، لا نطبق فلتر النوع
            bool shouldApplyTypeFilter = !string.IsNullOrWhiteSpace(caseType) ||
                                          (!isSearchMode && !string.IsNullOrEmpty(Category));

            if (shouldApplyTypeFilter)
            {
                if (isOtherCategory)
                {
                    query = query.Where(x => !excludedCategories.Contains(x.Type));
                }
                else if (!string.IsNullOrEmpty(targetType))
                {
                    query = query.Where(x => x.Type == targetType);
                }
            }

            return query;
        }
        private string NormalizeArabic(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            string text = input;

            text = Regex.Replace(text, "[\u064B-\u065F]", "");

            text = text.Replace("أ", "ا")
                       .Replace("إ", "ا")
                       .Replace("آ", "ا");

            // توحيد الياء
            text = text.Replace("ى", "ي");

            // توحيد التاء المربوطة مع الهاء
            text = text.Replace("ة", "ه");

            return text;
        }

        private void GenerateVariantsRecursive(string input, int index, StringBuilder current, HashSet<string> variants)
        {
            if (index == input.Length)
            {
                variants.Add(current.ToString());
                return;
            }

            char ch = input[index];
            var possibleChars = GetArabicCharacterVariants(ch);

            foreach (var variant in possibleChars)
            {
                current.Append(variant);
                GenerateVariantsRecursive(input, index + 1, current, variants);
                current.Length--; // Remove the last character for backtracking
            }
        }

        private List<char> GetArabicCharacterVariants(char ch)
        {
            var variants = new List<char>();

            switch (ch)
            {
                case 'ا':
                    variants.AddRange(new[] { 'ا', 'أ', 'إ', 'آ' });
                    break;
                case 'أ':
                case 'إ':
                case 'آ':
                    variants.AddRange(new[] { 'ا', 'أ', 'إ', 'آ' });
                    break;
                case 'ي':
                    variants.AddRange(new[] { 'ي', 'ى' });
                    break;
                case 'ى':
                    variants.AddRange(new[] { 'ي', 'ى' });
                    break;
                case 'ه':
                    variants.AddRange(new[] { 'ه', 'ة' });
                    break;
                case 'ة':
                    variants.AddRange(new[] { 'ه', 'ة' });
                    break;
                case 'و':
                    variants.AddRange(new[] { 'و', 'ؤ' });
                    break;
                case 'ؤ':
                    variants.AddRange(new[] { 'و', 'ؤ' });
                    break;
                default:
                    variants.Add(ch);
                    break;
            }

            return variants;
        }
        private void PopulateDataGrid(List<Cases> cases)
        {
            data.Rows.Clear();

            if (cases == null || cases.Count == 0)
            {
                data.RowCount = Math.Max(1, pageSize);
                return;
            }

            // Configure column visibility
            //data.Columns[10].Visible = Category == "مستأنف" || isSearchMode; // Column3: اسم الأم
            //if (!isSearchMode)
            //    data.Columns[10].Visible = Category == "مستأنف";
            //else
            //    data.Columns[10].Visible = true;

            var orderedCases = OrderByInventoryNumber(cases);
            data.RowCount = Math.Max(orderedCases.Count, pageSize);

            for (int i = 0; i < orderedCases.Count; i++)
            {
                int globalSerialNumber = ((currentPage - 1) * pageSize) + i + 1;
                PopulateRow(data.Rows[i], orderedCases[i], globalSerialNumber);
            }
        }

        private void PopulateRow(DataGridViewRow row, Cases caseData, int serialNumber)
        {
            var cells = row.Cells;

            cells[0].Value = serialNumber;             // Column9: م
            cells[1].Value = caseData.Id;              // Column11: Id (مخفي)
            cells[2].Value = caseData.InventoryNum;    // Column2: رقم الحصر
            cells[3].Value = caseData.InventoryYear;   // Column14: سنة الحصر
            cells[4].Value = caseData.CaseNum;         // Column1: رقم القضية
            cells[5].Value = caseData.CaseYear;        // Column15: سنة القضية
            cells[6].Value = caseData.TotalNumber;     // Column7: الرقم الكلي
            cells[7].Value = caseData.TotalNumberYear; // Column24: سنة الرقم الكلي
            cells[8].Value = caseData.Name;            // Column4: الاسم
            cells[9].Value = caseData.Address;         // Column5: العنوان
            cells[10].Value = caseData.MotherName;     // Column3: اسم الأم
            cells[11].Value = caseData.CaseDescision;  // Column6: الحكم
            cells[12].Value = caseData.DateDescision;  // Column18: تاريخ الحكم
            cells[13].Value = caseData.Charge;         // Column12: التهمة
            cells[14].Value = caseData.X13;            // Column20: السداد
            cells[15].Value = caseData.PaymentDate;    // Column21: تاريخ السداد
            cells[16].Value = caseData.SessionDate;    // Column22: تاريخ الجلسة
            cells[17].Value = caseData.Actions;        // Column23: التصرفات
            cells[18].Value = caseData.Type;           // Column19: التصنيف
            cells[19].Value = Properties.Resources.download; // Column8: تحميل الملفات
            cells[20].Value = Properties.Resources.delete;   // Column10: مسح
        }

        #endregion

        #region Search Methods

        public async void Search(string searchTerm, string searchAddress = "", string searchCaseCount = "", string caseType = "", string inventoryNumber = "")
        {
            currentSearchTerm = searchTerm?.Trim() ?? string.Empty;
            currentSearchAddress = searchAddress?.Trim() ?? string.Empty;
            currentSearchCaseCount = searchCaseCount?.Trim() ?? string.Empty;
            currentSearchCaseType = caseType?.Trim() ?? string.Empty;
            currentSearchInventoryNumber = inventoryNumber?.Trim() ?? string.Empty; // NEW

            CurrentSearchType = caseType?.Trim() ?? string.Empty;


            bool hasTerm = !string.IsNullOrWhiteSpace(currentSearchTerm);
            bool hasAddress = !string.IsNullOrWhiteSpace(searchAddress);
            bool hasCaseCount = !string.IsNullOrWhiteSpace(searchCaseCount);
            bool hasType = !string.IsNullOrWhiteSpace(caseType);
            bool hasInventoryNumber = !string.IsNullOrWhiteSpace(inventoryNumber); // NEW

            isSearchMode = hasTerm || hasAddress || hasCaseCount || hasType || hasInventoryNumber;
            currentPage = 1;

            try
            {
                if (!isSearchMode)
                {
                    HidePrintButton();
                    await LoadDataAsync();
                    return;
                }

                data.Enabled = false;
                guna2Panel1.Visible = false;
                await LoadDataAsync(searchAddress, searchCaseCount, caseType, inventoryNumber);

                if (totalRecords == 0)
                {
                    HidePrintButton();
                    MessageBox.Show("لا يوجد مطابقة مع معايير البحث", "نتائج البحث",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    ShowPrintButton();
                }

                if (!Authority.IsAdmin())
                    HandleLogs.AddLogs(Authority.User.Name, 3, currentSearchTerm);
            }
            catch (Exception err)
            {
                MessageBox.Show($"خطأ في البحث: {err.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                data.Enabled = true;
            }
        }

        private void ShowPrintButton()
        {
            // الوصول للـ Home control والتحكم في زر الطباعة
            var homeControl = this.Parent?.Parent as Home;
            if (homeControl?.PrintSearchBtn != null)
            {
                homeControl.PrintSearchBtn.Visible = true;
            }
        }

        private void HidePrintButton()
        {
            var homeControl = this.Parent?.Parent as Home;
            if (homeControl?.PrintSearchBtn != null)
            {
                homeControl.PrintSearchBtn.Visible = false;
            }
        }


        public void ClearSearch()
        {
            currentSearchTerm = string.Empty;
            isSearchMode = false;
            currentPage = 1;
            _ = LoadDataAsync();
        }

        #endregion

        #region Event Handlers

        private void data_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || data.Rows[e.RowIndex].Cells[ID_COLUMN].Value == null)
                return;

            try
            {
                var id = Convert.ToInt32(data.Rows[e.RowIndex].Cells[ID_COLUMN].Value);

                using (var context = new AppDbContext())
                {
                    var editCase = context.Cases.FirstOrDefault(x => x.Id == id);
                    if (editCase != null)
                    {
                        var home = (Home)this.Parent.Parent;
                        home.editCrime1.LoadData(editCase,CurrentSearchType);
                        home.editCrime1.BringToFront();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح القضية: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void data_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // تجاهل لو ضغط على الهيدر

            var clickedColumn = data.Columns[e.ColumnIndex].Name;

            if (clickedColumn == "Column8") // عمود التحميل
            {
                _ = HandleDownloadClickAsync(e.RowIndex);
            }
            else if (clickedColumn == "Column10") // عمود الحذف
            {
                _ = HandleDeleteClickAsync(e.RowIndex);
            }
        }

        private async Task HandleDownloadClickAsync(int rowIndex)
        {
            try
            {
                var caseId = Convert.ToInt32(data.Rows[rowIndex].Cells[ID_COLUMN].Value);

                using (var context = new AppDbContext())
                {
                    var caseData = await context.Cases
                        .FirstOrDefaultAsync(f => f.Id == caseId);

                    if (caseData?.FileId != null)
                    {
                        await RetrieveFileFromDatabaseAsync(caseData.FileId, caseData.Name, caseData.Type);
                    }
                    else
                    {
                        MessageBox.Show("لا يوجد ملف مرفق مع هذه القضية", "تنبيه",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الملف: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task HandleDeleteClickAsync(int rowIndex)
        {
            if (!Authority.CanDelete())
            {
                MessageBox.Show("لا يمكنك مسح البيانات \nيجب ان تتطلب الصلاحية من الظابط المختص",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var response = MessageBox.Show("هل أنت متاكد من أنك تريد مسح البيانات؟", "تنبيه",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (response != DialogResult.Yes) return;

            var confirmation = MessageBox.Show("سيتم مسح البيانات نهائياً\nهل انت متأكد؟", "تحذير",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes) return;

            try
            {
                var caseId = Convert.ToInt32(data.Rows[rowIndex].Cells[ID_COLUMN].Value);

                using (var context = new AppDbContext())
                {
                    var deletedCase = await context.Cases.FirstOrDefaultAsync(f => f.Id == caseId);

                    if (deletedCase != null)
                    {
                        deletedCase.IsActive = false;
                        await context.SaveChangesAsync();

                        // Log deletion for non-admin users
                        if (!Authority.IsAdmin())
                        {
                            HandleLogs.AddLogs(Authority.User.Name, 1, deletedCase.Name, deletedCase.Type);
                        }

                        MessageBox.Show("تم مسح البيانات بنجاح", "تم",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Reload current page
                        await LoadDataAsync();
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في مسح القضية: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task RetrieveFileFromDatabaseAsync(int fileId, string caseName, string caseType)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var fileEntity = await context.CasesFiles
                        .FirstOrDefaultAsync(f => f.CasesFilesId == fileId);

                    if (fileEntity?.FileContent == null)
                    {
                        MessageBox.Show("لا يوجد ملف!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    using (var saveFileDialog = new SaveFileDialog())
                    {
                        saveFileDialog.FileName = fileEntity.FileName;
                        saveFileDialog.Filter = "جميع الملفات (*.*)|*.*";
                        saveFileDialog.Title = "حفظ الملف";

                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            //await File.WriteAllBytesAsync(saveFileDialog.FileName, fileEntity.FileContent);

                            MessageBox.Show($"تم حفظ الملف بنجاح في:\n{saveFileDialog.FileName}",
                                          "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Log file download for non-admin users
                            if (!Authority.IsAdmin())
                            {
                                HandleLogs.AddLogs(Authority.User.Name, 5, caseName, caseType);
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في استرجاع الملف: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Utility Methods

        public async void ReloadData()
        {
            await LoadDataAsync();
        }

        private List<Cases> OrderByInventoryNumber(List<Cases> cases)
        {
            if (cases == null || cases.Count == 0)
                return new List<Cases>();

            try
            {
                var results = new Dictionary<int, string>();

                foreach (var item in cases)
                {
                    string sortKey = "";

                    if (!string.IsNullOrEmpty(item.InventoryNum) && item.InventoryNum.Contains('/'))
                    {
                        var parts = item.InventoryNum.Split('/');
                        sortKey = parts.Length > 1 ? parts[1] : item.InventoryNum;
                    }
                    else
                    {
                        sortKey = item.InventoryNum ?? "";
                    }

                    results[item.Id] = sortKey;
                }

                var orderedIds = results
                    .OrderBy(x => x.Value, StringComparer.OrdinalIgnoreCase)
                    .Select(x => x.Key)
                    .ToList();

                return orderedIds
                    .Select(id => cases.First(c => c.Id == id))
                    .ToList();
            }
            catch (Exception)
            {
                return cases; // Return original list if ordering fails
            }
        }

        private void ShowDatabaseError()
        {
            MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا",
                          "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion

        #region Public Properties and Methods

        public (int currentPage, int totalPages, int totalRecords, int pageSize) GetPaginationInfo()
        {
            return (currentPage, totalPages, totalRecords, pageSize);
        }

        public bool IsSearchMode => isSearchMode;
        public string CurrentSearchTerm => currentSearchTerm;

        public async Task RefreshAsync()
        {
            await LoadDataAsync();
        }

        #endregion

        #region Designer Event Handlers

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {
            // Paint event handler - kept for designer compatibility
        }

        private void data_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Cell content click handler - kept for designer compatibility
        }



        //public async Task PrintAllSearchResultsAsync()
        //{
        //    try
        //    {
        //        // التحقق من وجود نتائج للطباعة
        //        if (!isSearchMode || totalRecords == 0)
        //        {
        //            MessageBox.Show("لا توجد نتائج بحث لطباعتها", "تنبيه",
        //                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //            return;
        //        }

        //        // تأكيد الطباعة
        //        var result = MessageBox.Show(
        //            $"هل تريد طباعة جميع النتائج؟\nعدد السجلات: {totalRecords}",
        //            "تأكيد الطباعة",
        //            MessageBoxButtons.YesNo,
        //            MessageBoxIcon.Question
        //        );

        //        if (result != DialogResult.Yes)
        //            return;

        //        // عرض رسالة انتظار
        //        Cursor.Current = Cursors.WaitCursor;
        //        data.Enabled = false;

        //        using (var context = new AppDbContext())
        //        {
        //            // بناء نفس الاستعلام المستخدم في البحث
        //            IQueryable<Cases> query = BuildBaseQuery(context, currentSearchAddress,
        //                currentSearchCaseCount, currentSearchCaseType);

        //            // تطبيق فلتر البحث بالاسم/الرقم القومي إن وُجد
        //            if (!string.IsNullOrWhiteSpace(currentSearchTerm))
        //            {
        //                var normalizedSearch = NormalizeArabic(currentSearchTerm).ToLower();
        //                query = query.Where(c =>
        //                    (!string.IsNullOrEmpty(c.NormalizedName) &&
        //                     c.NormalizedName.Contains(normalizedSearch)) ||
        //                    (!string.IsNullOrEmpty(c.SSN) &&
        //                     c.SSN.Contains(currentSearchTerm))
        //                );
        //            }

        //            // جلب جميع النتائج (بدون pagination)
        //            var allResults = await query
        //                .OrderBy(c => c.NormalizedName)
        //                .AsNoTracking()
        //                .ToListAsync();

        //            if (allResults.Count == 0)
        //            {
        //                MessageBox.Show("لا توجد نتائج للطباعة", "تنبيه",
        //                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                return;
        //            }

        //            // ترتيب النتائج حسب رقم الحصر
        //            var orderedResults = OrderByInventoryNumber(allResults);

        //            // إنشاء مستند الطباعة
        //            PrintDocument printDoc = new PrintDocument();
        //            int currentIndex = 0;
        //            int itemsPerPage = 20; // عدد السجلات في كل صفحة

        //            printDoc.PrintPage += (s, ev) =>
        //            {
        //                System.Drawing.Font titleFont = new System.Drawing.Font("Arial", 18, FontStyle.Bold);
        //                System.Drawing.Font headerFont = new System.Drawing.Font("Arial", 11, FontStyle.Bold);
        //                System.Drawing.Font bodyFont = new System.Drawing.Font("Arial", 9);
        //                System.Drawing.Font smallFont = new System.Drawing.Font("Arial", 8);

        //                float yPos = 40;
        //                float leftMargin = ev.MarginBounds.Left;
        //                float rightMargin = ev.MarginBounds.Right;
        //                float centerX = (leftMargin + rightMargin) / 2;

        //                // عنوان المستند (في الصفحة الأولى فقط)
        //                if (currentIndex == 0)
        //                {
        //                    string title = "نتائج البحث - مركز شرطة ديروط";
        //                    SizeF titleSize = ev.Graphics.MeasureString(title, titleFont);
        //                    ev.Graphics.DrawString(title, titleFont, Brushes.Black,
        //                        new PointF(centerX - titleSize.Width / 2, yPos));
        //                    yPos += 35;

        //                    // معلومات البحث
        //                    if (!string.IsNullOrEmpty(currentSearchTerm))
        //                    {
        //                        ev.Graphics.DrawString($"البحث عن: {currentSearchTerm}", headerFont,
        //                            Brushes.DarkBlue, new PointF(rightMargin - 250, yPos));
        //                        yPos += 22;
        //                    }
        //                    if (!string.IsNullOrEmpty(currentSearchCaseType))
        //                    {
        //                        ev.Graphics.DrawString($"النوع: {currentSearchCaseType}", headerFont,
        //                            Brushes.DarkBlue, new PointF(rightMargin - 250, yPos));
        //                        yPos += 22;
        //                    }
        //                    if (!string.IsNullOrEmpty(currentSearchAddress))
        //                    {
        //                        ev.Graphics.DrawString($"العنوان: {currentSearchAddress}", headerFont,
        //                            Brushes.DarkBlue, new PointF(rightMargin - 250, yPos));
        //                        yPos += 22;
        //                    }
        //                    if (!string.IsNullOrEmpty(currentSearchCaseCount))
        //                    {
        //                        ev.Graphics.DrawString($"عدد الأحكام: {currentSearchCaseCount} فأكثر", headerFont,
        //                            Brushes.DarkBlue, new PointF(rightMargin - 250, yPos));
        //                        yPos += 22;
        //                    }

        //                    ev.Graphics.DrawString($"إجمالي النتائج: {allResults.Count} سجل",
        //                        headerFont, Brushes.DarkGreen,
        //                        new PointF(rightMargin - 250, yPos));
        //                    yPos += 30;

        //                    // خط فاصل
        //                    ev.Graphics.DrawLine(new Pen(Color.Black, 2), leftMargin, yPos, rightMargin, yPos);
        //                    yPos += 12;
        //                }

        //                // طباعة السجلات
        //                int itemsOnThisPage = 0;
        //                while (currentIndex < orderedResults.Count && itemsOnThisPage < itemsPerPage)
        //                {
        //                    var record = orderedResults[currentIndex];

        //                    // رقم السجل والاسم (سطر واحد)
        //                    string mainLine = $"{currentIndex + 1}. {record.Name}";
        //                    ev.Graphics.DrawString(mainLine, headerFont,
        //                        Brushes.Black, new PointF(rightMargin - 450, yPos));
        //                    yPos += 18;

        //                    // الرقم القومي والعنوان
        //                    if (!string.IsNullOrEmpty(record.SSN))
        //                    {
        //                        ev.Graphics.DrawString($"الرقم القومي: {record.SSN}", bodyFont,
        //                            Brushes.DarkSlateGray, new PointF(rightMargin - 430, yPos));
        //                        yPos += 16;
        //                    }

        //                    ev.Graphics.DrawString($"العنوان: {record.Address}", bodyFont,
        //                        Brushes.DarkSlateGray, new PointF(rightMargin - 430, yPos));
        //                    yPos += 16;

        //                    // رقم الحصر والقضية
        //                    string caseInfo = $"حصر: {record.InventoryNum}/{record.InventoryYear} | قضية: {record.CaseNum}/{record.CaseYear}";
        //                    ev.Graphics.DrawString(caseInfo, smallFont,
        //                        Brushes.DarkBlue, new PointF(rightMargin - 430, yPos));
        //                    yPos += 14;

        //                    // النوع والتهمة
        //                    string typeCharge = $"النوع: {record.Type}";
        //                    if (!string.IsNullOrEmpty(record.Charge))
        //                        typeCharge += $" | التهمة: {record.Charge}";
        //                    ev.Graphics.DrawString(typeCharge, smallFont,
        //                        Brushes.DarkMagenta, new PointF(rightMargin - 430, yPos));
        //                    yPos += 14;

        //                    // الحكم
        //                    if (!string.IsNullOrEmpty(record.CaseDescision))
        //                    {
        //                        ev.Graphics.DrawString($"الحكم: {record.CaseDescision}", smallFont,
        //                            Brushes.DarkRed, new PointF(rightMargin - 430, yPos));
        //                        yPos += 14;
        //                    }

        //                    // خط فاصل خفيف
        //                    ev.Graphics.DrawLine(Pens.LightGray, leftMargin + 20, yPos,
        //                        rightMargin - 20, yPos);
        //                    yPos += 8;

        //                    currentIndex++;
        //                    itemsOnThisPage++;

        //                    // التحقق من وجود مساحة كافية
        //                    if (yPos > ev.MarginBounds.Bottom - 60)
        //                        break;
        //                }

        //                // رقم الصفحة وتاريخ الطباعة
        //                int pageNumber = (currentIndex / itemsPerPage) + (currentIndex % itemsPerPage > 0 ? 1 : 0);
        //                string footerText = $"صفحة {pageNumber} | تاريخ الطباعة: {DateTime.Now:yyyy/MM/dd HH:mm}";
        //                SizeF footerSize = ev.Graphics.MeasureString(footerText, smallFont);
        //                ev.Graphics.DrawString(footerText, smallFont, Brushes.Gray,
        //                    new PointF(centerX - footerSize.Width / 2, ev.MarginBounds.Bottom + 20));

        //                // هل هناك صفحات أخرى؟
        //                ev.HasMorePages = currentIndex < orderedResults.Count;
        //            };

        //            // عرض معاينة الطباعة
        //            PrintPreviewDialog previewDialog = new PrintPreviewDialog
        //            {
        //                Document = printDoc,
        //                Width = 1000,
        //                Height = 700,
        //                StartPosition = FormStartPosition.CenterScreen,
        //                Text = "معاينة الطباعة - نتائج البحث"
        //            };

        //            previewDialog.ShowDialog();

        //            // تسجيل العملية
        //            if (!Authority.IsAdmin())
        //            {
        //                HandleLogs.AddLogs(Authority.User.Name, 5,
        //                    $"طباعة نتائج البحث - {totalRecords} سجل");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"حدث خطأ أثناء إعداد الطباعة: {ex.Message}",
        //            "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //    finally
        //    {
        //        Cursor.Current = Cursors.Default;
        //        data.Enabled = true;
        //    }
        //}

        public async Task PrintAllSearchResultsAsync()
        {
            try
            {
                // التحقق من وجود نتائج للطباعة
                if (!isSearchMode || totalRecords == 0)
                {
                    MessageBox.Show("لا توجد نتائج بحث لطباعتها", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // تأكيد الطباعة
                var result = MessageBox.Show(
                    $"هل تريد طباعة جميع النتائج؟\nعدد السجلات: {totalRecords}",
                    "تأكيد الطباعة",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes)
                    return;

                // عرض رسالة انتظار
                Cursor.Current = Cursors.WaitCursor;
                data.Enabled = false;

                using (var context = new AppDbContext())
                {
                    // بناء نفس الاستعلام المستخدم في البحث
                    IQueryable<Cases> query = BuildBaseQuery(context, currentSearchAddress,
                        currentSearchCaseCount, currentSearchCaseType);

                    // تطبيق فلتر البحث بالاسم/الرقم القومي إن وُجد
                    if (!string.IsNullOrWhiteSpace(currentSearchTerm))
                    {
                        var normalizedSearch = NormalizeArabic(currentSearchTerm).ToLower();
                        query = query.Where(c =>
                            (!string.IsNullOrEmpty(c.NormalizedName) &&
                             c.NormalizedName.Contains(normalizedSearch)) ||
                            (!string.IsNullOrEmpty(c.SSN) &&
                             c.SSN.Contains(currentSearchTerm))
                        );
                    }

                    // جلب جميع النتائج (بدون pagination)
                    var allResults = await query
                        .OrderBy(c => c.NormalizedName)
                        .AsNoTracking()
                        .ToListAsync();

                    if (allResults.Count == 0)
                    {
                        MessageBox.Show("لا توجد نتائج للطباعة", "تنبيه",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // ترتيب النتائج حسب رقم الحصر
                    var orderedResults = OrderByInventoryNumber(allResults);

                    // إنشاء مستند الطباعة (Landscape orientation)
                    PrintDocument printDoc = new PrintDocument();
                    printDoc.DefaultPageSettings.Landscape = true; // وضع أفقي
                    printDoc.DefaultPageSettings.Margins = new Margins(20, 20, 20, 20); // هامش أصغر لزيادة العرض

                    int currentIndex = 0;
                    int itemsPerPage = 18; // عدد السجلات في كل صفحة

                    printDoc.PrintPage += (s, ev) =>
                    {
                        System.Drawing.Font headerOrgFont = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);
                        System.Drawing.Font titleFont = new System.Drawing.Font("Segoe UI", 13, FontStyle.Bold);
                        System.Drawing.Font headerFont = new System.Drawing.Font("Segoe UI", 8, FontStyle.Bold);
                        System.Drawing.Font cellFont = new System.Drawing.Font("Segoe UI", 7);
                        System.Drawing.Font footerFont = new System.Drawing.Font("Segoe UI", 8);

                        float yPos = 30;
                        float leftMargin = ev.MarginBounds.Left;
                        float rightMargin = ev.MarginBounds.Right;
                        float centerX = (leftMargin + rightMargin) / 2;
                        float pageWidth = rightMargin - leftMargin;
                        float currentX = 0;
                        // رأس الصفحة (في كل صفحة)
                        if (currentIndex == 0)
                        {
                            // معلومات الجهة في الأعلى من اليمين
                            StringFormat rightAlign = new StringFormat
                            {
                                Alignment = StringAlignment.Far,
                                LineAlignment = StringAlignment.Near
                            };

                            ev.Graphics.DrawString("مديرية امن اسيوط", headerOrgFont, Brushes.Black,
                                new PointF(rightMargin, yPos), rightAlign);
                            yPos += 18;
                            ev.Graphics.DrawString("مركز شرطة ديروط", headerOrgFont, Brushes.Black,
                                new PointF(rightMargin, yPos), rightAlign);
                            yPos += 18;
                            ev.Graphics.DrawString("وحدة المباحث", headerOrgFont, Brushes.Black,
                                new PointF(rightMargin, yPos), rightAlign);
                            yPos += 25;

                            // العنوان في المنتصف
                            //string title = "نتائج البحث";
                            //SizeF titleSize = ev.Graphics.MeasureString(title, titleFont);
                            //ev.Graphics.DrawString(title, titleFont, Brushes.Black,
                            //    new PointF(centerX - titleSize.Width / 2, yPos));
                            //yPos += 22;

                            // معلومات البحث في سطر واحد
                            string searchInfo = "";
                            if (!string.IsNullOrEmpty(currentSearchCaseType))
                                searchInfo += $"النوع: {currentSearchCaseType} | ";
                            if (!string.IsNullOrEmpty(currentSearchTerm))
                                searchInfo += $"البحث: {currentSearchTerm} | ";
                            if (!string.IsNullOrEmpty(currentSearchAddress))
                                searchInfo += $"العنوان: {currentSearchAddress} | ";
                            if (!string.IsNullOrEmpty(currentSearchCaseCount))
                                searchInfo += $"عدد الأحكام: {currentSearchCaseCount}+ | ";
                            searchInfo += $"النتائج: {allResults.Count}";

                            SizeF searchSize = ev.Graphics.MeasureString(searchInfo, footerFont);
                            ev.Graphics.DrawString(searchInfo, footerFont, Brushes.DarkBlue,
                                new PointF(centerX - searchSize.Width / 2, yPos));
                            yPos += 20;
                        }

                        // تعريف أعمدة الجدول (من اليمين لليسار) - بدون عمودي التحميل والمسح
                        string[] headers = { "م", "الحصر", "السنة", "القضية", "السنة", "الرقم الكلي",
                    "سنة الرقم الكلي", "الاسم", "العنوان", "اسم الأم", "الحكم", "تاريخ الحكم",
                    "التهمة", "السداد", "تاريخ السداد", "تاريخ الجلسة", "التصرفات", "التصنيف" };

                        // عرض كل عمود بشكل أكبر للعرض الأفقي
                        float[] columnWidths = {
                            25, 40, 35, 40, 35, 45, 40,
                            120, // الاسم
                            80,  // العنوان
                            70,  // اسم الأم
                            90,  // الحكم
                            55,  // تاريخ الحكم
                            100, // التهمة
                            50,  // السداد
                            55,  // تاريخ السداد
                            55,  // تاريخ الجلسة
                            65,  // التصرفات
                            65   // التصنيف
                        };


                        currentX = rightMargin;
                        float headerHeight =0;
                        // رسم رأس الجدول
                        for (int i = 0; i < headers.Length; i++)
                        {
                            currentX -= columnWidths[i];
                            headerHeight = 45; // نفس ارتفاع الصفوف أو أكبر شوية
                            RectangleF headerRect = new RectangleF(currentX, yPos, columnWidths[i], headerHeight);

                            // خلفية زرقاء للرأس
                            ev.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(0, 112, 192)), headerRect);

                            // نص الرأس
                            StringFormat sf = new StringFormat
                            {
                                Alignment = StringAlignment.Center,
                                LineAlignment = StringAlignment.Center,
                                FormatFlags = StringFormatFlags.DirectionRightToLeft,
                                Trimming = StringTrimming.Word
                            };

                            ev.Graphics.DrawString(headers[i], headerFont, Brushes.White, headerRect, sf);

                            // حدود الخلية
                            ev.Graphics.DrawRectangle(Pens.Black, headerRect.X, headerRect.Y, headerRect.Width, headerRect.Height);
                        }

                        yPos += headerHeight;

                        // طباعة صفوف البيانات
                        int itemsOnThisPage = 0;
                        int maxItemsPerPage = 18;

                        while (currentIndex < orderedResults.Count && itemsOnThisPage < maxItemsPerPage)
                        {
                            var record = orderedResults[currentIndex];

                            // حساب ارتفاع الصف بناءً على المحتوى
                            float rowHeight = 40; // ارتفاع أساسي أكبر

                            // تحضير بيانات الصف
                            string[] rowData = {
                        (currentIndex + 1).ToString(),                    // م
                        record.InventoryNum?.ToString() ?? "",            // الحصر
                        record.InventoryYear?.ToString() ?? "",           // السنة
                        record.CaseNum?.ToString() ?? "",                 // القضية
                        record.CaseYear?.ToString() ?? "",                // السنة
                        record.TotalNumber?.ToString() ?? "",             // الرقم الكلي
                        record.TotalNumberYear?.ToString() ?? "",         // سنة الرقم الكلي
                        record.Name ?? "",                                // الاسم
                        record.Address ?? "",                             // العنوان
                        record.MotherName ?? "",                          // اسم الأم
                        record.CaseDescision ?? "",                       // الحكم
                        record.DateDescision ?? "", // تاريخ الحكم
                        record.Charge ?? "",                              // التهمة
                        record.X13 ?? "",                                 // السداد
                        record.PaymentDate ?? "", // تاريخ السداد
                        record.SessionDate ?? "", // تاريخ الجلسة
                        record.Actions ?? "",                             // التصرفات
                        record.Type ?? ""                                 // التصنيف
                    };

                            // رسم الخلايا
                            currentX = rightMargin;
                            for (int i = 0; i < rowData.Length; i++)
                            {
                                currentX -= columnWidths[i];
                                RectangleF cellRect = new RectangleF(currentX, yPos, columnWidths[i], rowHeight);

                                // خلفية الخلية (لون متناوب)
                                if (itemsOnThisPage % 2 == 0)
                                    ev.Graphics.FillRectangle(Brushes.White, cellRect);
                                else
                                    ev.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(230, 240, 255)), cellRect);

                                // نص الخلية مع إمكانية التفاف النص
                                StringFormat sf = new StringFormat
                                {
                                    Alignment = StringAlignment.Center,
                                    LineAlignment = StringAlignment.Center,
                                    FormatFlags = StringFormatFlags.DirectionRightToLeft, // يسمح بالكتابة من اليمين لليسار
                                    Trimming = StringTrimming.Word,                      // لا يقص النص
                                };

                                ev.Graphics.DrawString(rowData[i], cellFont, Brushes.Black, cellRect, sf);

                                // حدود الخلية
                                ev.Graphics.DrawRectangle(Pens.Gray, cellRect.X, cellRect.Y, cellRect.Width, cellRect.Height);
                            }

                            yPos += rowHeight;
                            currentIndex++;
                            itemsOnThisPage++;

                            // التحقق من المساحة المتبقية
                            if (yPos > ev.MarginBounds.Bottom - 40)
                                break;
                        }

                        // رقم الصفحة وتاريخ الطباعة
                        int pageNumber = (int)Math.Ceiling((double)(currentIndex) / maxItemsPerPage);
                        string footerText = $"صفحة {pageNumber} | تاريخ الطباعة: {DateTime.Now:yyyy/MM/dd HH:mm}";
                        SizeF footerSize = ev.Graphics.MeasureString(footerText, footerFont);
                        ev.Graphics.DrawString(footerText, footerFont, Brushes.Gray,
                            new PointF(centerX - footerSize.Width / 2, ev.MarginBounds.Bottom + 15));

                        // هل هناك صفحات أخرى؟
                        ev.HasMorePages = currentIndex < orderedResults.Count;
                    };

                    // عرض معاينة الطباعة
                    PrintPreviewDialog previewDialog = new PrintPreviewDialog
                    {
                        Document = printDoc,
                        Width = 1000,
                        Height = 700,
                        StartPosition = FormStartPosition.CenterScreen,
                        Text = "معاينة الطباعة - نتائج البحث"
                    };

                    previewDialog.ShowDialog();

                    // تسجيل العملية
                    if (!Authority.IsAdmin())
                    {
                        HandleLogs.AddLogs(Authority.User.Name, 5,
                            $"طباعة نتائج البحث - {totalRecords} سجل");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء إعداد الطباعة: {ex.Message}",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
                data.Enabled = true;
            }
        }       
        #endregion
    }
}