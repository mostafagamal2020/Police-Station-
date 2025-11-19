using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Police_Station;
using Police_Station.Data;
using Police_Station.Models;

public class SyncDatabases
{
    private LocalDatabase _serverDbContext;
    private AppDbContext _localDbContext;
    private HttpClient _httpClient;
    private bool _isSyncInProgress = false;
    Thread thread;
    public SyncDatabases(LocalDatabase localDbContext, AppDbContext serverDbContext, HttpClient httpClient)
    {
        _localDbContext = serverDbContext;
        _serverDbContext = localDbContext;
        _httpClient = httpClient;
    }

    // Triggered when new data is added or updated
    public async Task OnDataChanged()
    {
        thread = new Thread(SyncToServer);
        Console.WriteLine("Data change detected. Initiating sync process...");

        if (_isSyncInProgress)
        {
            Console.WriteLine("Sync already in progress. Skipping duplicate trigger.");
            return;
        }

        _isSyncInProgress = true;

        try
        {
            while (!await TrySync())
            {
                Console.WriteLine("Server is offline. Retrying sync...");
                await Task.Delay(TimeSpan.FromSeconds(10)); // Retry every 10 seconds
            }

            Console.WriteLine("Sync completed successfully.");
        }
        finally
        {

            _isSyncInProgress = false;
        }
    }

    // Try to sync local changes with the server
    private async Task<bool> TrySync()
    {

        if (!await IsServerOnline())
        {
            return false;
        }
        try
        {
            thread.Start();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error not Meant: {ex.Message}");
            return false;
        }
    }

    // Check if the server is online
    private async Task<bool> IsServerOnline()
    {
        try
        {
            var response = await _httpClient.GetAsync("https://www.google.com");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    // Synchronize the latest data to the server
    public void SyncToServer()
    {
        var localContext = new AppDbContext();
        var serverContext = new LocalDatabase();
        var CasesNumber = localContext.Cases.Count();
        for (int i = 0; i < CasesNumber; i += 100)
        {
            var localCases = localContext.Cases.Skip(i).Take(100).ToList();
            var DeletedCases = serverContext.Cases.Skip(i).Take(100).ToList();
            foreach (var localCase in localCases)
            {
                var serverCase = serverContext.Cases.FirstOrDefault(c => c.Id == localCase.Id);

                if (serverCase == null)
                {
                    var oldFile = localContext.CasesFiles.FirstOrDefault(c => c.CasesFilesId == localCase.FileId);
                    var addedCase = new Cases
                    {
                        Id = localCase.Id,
                        Name = localCase.Name,
                        MotherName = localCase.MotherName,
                        InventoryNum = localCase.InventoryNum,
                        CaseDescision = localCase.CaseDescision,
                        Type = localCase.Type,
                        IsActive = localCase.IsActive,
                        Address = localCase.Address,
                        CaseNum = localCase.CaseNum,
                        Charge = localCase.Charge,
                        SSN = localCase.SSN,
                        File = new CasesFiles(),
                    };
                        //NormalizedName = !string.IsNullOrWhiteSpace(localCase.Name)
                        //    ? Helper.NormalizeArabic(localCase.Name)
                        //    : ""

                    serverContext.Cases.Add(addedCase);
                }
                else
                {
                    // Update existing case
                    serverCase.Id = localCase.Id;
                    serverCase.Name = localCase.Name;
                    serverCase.MotherName = localCase.MotherName;
                    serverCase.InventoryNum = localCase.InventoryNum;
                    serverCase.CaseDescision = localCase.CaseDescision;
                    serverCase.Type = localCase.Type;
                    serverCase.IsActive = localCase.IsActive;
                    serverCase.Address = localCase.Address;
                    serverCase.CaseNum = localCase.CaseNum;
                    serverCase.Charge = localCase.Charge;
                    serverCase.SSN = localCase.SSN;

                    // handle NormalizedName on update
                }
                    //serverCase.NormalizedName = !string.IsNullOrWhiteSpace(localCase.Name)
                    //    ? Helper.NormalizeArabic(localCase.Name)
                    //    : "";
            }

            foreach (var DeletedCase in DeletedCases)
            {
                var localCase = localContext.Cases.FirstOrDefault(c => c.Id == DeletedCase.Id);
                if (localCase == null)
                    serverContext.Cases.Remove(DeletedCase);
            }
            try
            {
                serverContext.SaveChanges();
                Console.WriteLine("Data synchronized successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during synchronization in Cases: {ex.Message}");
            }
        }
        var logs = serverContext.Logs.ToList();
        foreach (var log in logs)
        {
            var Newlog = new Log()
            {
                Name = log.Name,
                DateTime = log.DateTime,
                Description = log.Description,

            };
            localContext.Logs.Add(Newlog);
        }

        var users = localContext.Users.ToList();
        foreach (var user in users)
        {
            var serverUser = serverContext.Users.FirstOrDefault(c => c.Id == user.Id);
            if (serverUser != null)
            {
                serverUser.UserName = user.UserName;
                serverUser.Password = user.Password;
                serverUser.IsAdmin = user.IsAdmin;
                serverUser.CanAdd = user.CanAdd;
                serverUser.CanEdit = user.CanEdit;
                serverUser.CanDelete = user.CanDelete;
                serverUser.Name = user.Name;
            }
            else
            {
                Users newUser = new Users()
                {
                    CanAdd = user.CanAdd,
                    CanEdit = user.CanEdit,
                    CanDelete = user.CanDelete,
                    Name = user.Name,
                    UserName = user.UserName,
                    Password = user.Password,
                    IsAdmin = user.IsAdmin,
                };
                serverContext.Users.Add(newUser);
            }
        }
        try

        {
            serverContext.SaveChanges();
            localContext.SaveChanges();
            serverContext.Database.ExecuteSqlRaw("TRUNCATE TABLE Logs");
            serverContext.SaveChanges();
            Console.WriteLine("Data synchronized successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during synchronization: {ex.Message}");
        }
    }

}
