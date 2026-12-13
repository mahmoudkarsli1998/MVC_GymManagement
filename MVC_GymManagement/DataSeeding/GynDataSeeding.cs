using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MVC_GymManagement.DataSeeding
{
    public static class GynDataSeeding
    {
        public static async Task SeedDataAsync(GymDbContext gymDbContext, string seedFilesPath, ILogger logger, CancellationToken ct = default) 
        {
            try
            {
                if(!await gymDbContext.Plans.AnyAsync(ct))
                {
                    var plans = ReadJsonFile<Entities.Plan>("Plans.json", seedFilesPath);
                    if (plans.Count > 0) 
                    {
                        gymDbContext.Plans.AddRange(plans);
                        logger.LogInformation("Plans data seeded successfully. : {PlanCount}", plans.Count);
                    }
                    
                }

                if (gymDbContext.ChangeTracker.HasChanges()) 
                {
                    await gymDbContext.SaveChangesAsync(ct);
                }
            }
            catch 
            {
                logger.LogError("An error occurred while seeding the data.");
                throw;
            }
            
        }
        
        private static List<T> ReadJsonFile<T>(string fileName , string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }
            var jsonData = File.ReadAllText(filePath);
            // Options 
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                AllowTrailingCommas = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(jsonData) ?? new List<T>();
        }
    }
}
