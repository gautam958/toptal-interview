using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace toptal_interview;

public static class Reports
{
    // List all the dishes that have been over $49.9.
    public static void ListDishes(IEnumerable<Entity> meals)
    {
        var dishes = meals
            .Where(x => x.price > 49.9m)
            .SelectMany(x => new List<Entity> { x })
            .OrderBy(a => a.price)
            .Take(3);

        foreach (var dish in dishes)
        {
            Console.WriteLine($"{dish.name} - {dish.price}");
        }
        Console.WriteLine("---------------------------------------------");
    }

    // Find the 3 entries with the most recent date and time.
    // Print their names in chronological order (oldest first).
    public static void TopNDishes(IEnumerable<Entity> meals, int topN)
    {
        var datas = meals
            .OrderByDescending(x => x.date_consumed)
            .Take(topN)
            .OrderBy(x => x.date_consumed);

        foreach (var data in datas)
        {
            Console.WriteLine(data.name);
        }
        Console.WriteLine("---------------------------------------------");
    }

    // For user 10 between 2022-12-04 and 2022-12-10, sum each nutrient separately by meal type.
    // Report which meal type has the highest total proteins, which has the highest total carbs,
    // and which has the highest total fats — one line each.
    public static void NutrientData(IEnumerable<Entity> meals, string userId)
    {
        var filteredMeals = meals
            .Where(x => x.user_id == userId)
            .Where(x => x.date_consumed >= new DateTime(2022, 12, 4) && x.date_consumed <= new DateTime(2022, 12, 10))
            .SelectMany(x => new List<Entity> { x })
            .GroupBy(x => x.type)
            .Select(g => new
            {
                Type = g.Key,
                TotalProteins = g.Sum(x => x.protein),
                TotalCarbs = g.Sum(x => x.carbs),
                TotalFats = g.Sum(x => x.fat)
            })
            .ToList();

        var highestProteins = filteredMeals.OrderByDescending(x => x.TotalProteins).FirstOrDefault();
        var highestCarbs = filteredMeals.OrderByDescending(x => x.TotalCarbs).FirstOrDefault();
        var highestFats = filteredMeals.OrderByDescending(x => x.TotalFats).FirstOrDefault();

        Console.WriteLine($"User {userId} Nutrient Data (2022-12-04 to 2022-12-10):");
        Console.WriteLine($"Meal type with highest proteins: {highestProteins?.Type}");
        Console.WriteLine($"Meal type with highest carbs: {highestCarbs?.Type}");
        Console.WriteLine($"Meal type with highest fats: {highestFats?.Type}");
        Console.WriteLine("---------------------------------------------");
    }
    //Write a method that, for user "7", 
    // calculates totals for protein, carbs, and fat from 2022-11-01 to 2022-11-07, 
    // grouped by type, and prints which meal type has the highest total for each nutrient.

    public static void highestnutrient(IEnumerable<Entity> meals)
    {
        var filtermeals = meals.Where(x => x.user_id == "7")
        .Where(y => y.date_consumed >= new DateTime(2022, 11, 01) && y.date_consumed <= new DateTime(2022, 11, 07))
        .SelectMany(x => new List<Entity> { x })
        .GroupBy(x => x.type)
        .Select(x => new
        {
            type = x.Key,
            totalProtein = x.Sum(g => g.protein),
            totalcarbs = x.Sum(g => g.carbs),
            totalfat = x.Sum(g => g.fat)
        });

        var type = filtermeals.OrderByDescending(x => x.type);
        var highestProtein = filtermeals.OrderByDescending(x => x.totalProtein);
        var highestCarbs = filtermeals.OrderByDescending(x => x.totalcarbs);
        var highestFat = filtermeals.OrderByDescending(x => x.totalfat);

        Console.WriteLine($"User 7 Nutrient Data (2022-11-01 to 2022-11-07):");
        Console.WriteLine($"Meal type with highest proteins: {highestProtein.FirstOrDefault()?.type}");
        Console.WriteLine($"Meal type with highest carbs: {highestCarbs.FirstOrDefault()?.type}");
        Console.WriteLine($"Meal type with highest fats: {highestFat.FirstOrDefault()?.type}");

        Console.WriteLine("---------------------------------------------");

        //2. Daily meal comparison
        //For user "12", find the meal type with the highest total calories between 2022-10-01 and 2022-10-15. Group by type and print the result in one line.


        //3. Best protein source in a date window
        //Create a report for user "3" between 2022-12-01 and 2022-12-20 that:
        //groups meals by type
        //sums protein
        //prints the meal type with the highest protein value

        //4. Count and compare
        //For user "18", between 2022-09-20 and 2022-09-30: 
        //group by type
        //count how many meals each type has
        //print the meal type with the most entries
        //also print the total carbs for each type

        //5. Multi-user comparison
        //Write a method that accepts a userId and a date range, then:

        //filters all meals for that user
        //groups by type
        //calculates total fat, carbs, and protein
        //prints the top meal type for each nutrient

        //6. Advanced version
        //For each user in the dataset, between 2022-12-04 and 2022-12-10:

        //compute total protein, carbs, and fat per type
        //identify the meal type with highest protein
        //determine which user has the highest combined nutrient total




    }

}