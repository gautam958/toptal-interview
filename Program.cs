using System.Text.Json;

using toptal_interview;
using static toptal_interview.Reports;

var options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
};

var meals_Data = JsonSerializer.Deserialize<List<Entity>>(File.ReadAllText("meals.json"), options) ?? new List<Entity>();

Reports.ListDishes(meals_Data);

Reports.TopNDishes(meals_Data, 3);

Reports.NutrientData(meals_Data, "10");

Reports.highestnutrient(meals_Data);




