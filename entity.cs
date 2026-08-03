using System;

namespace toptal_interview;

public class Entity
{
   public int id { get; set; } = 0;
   public string? user_id { get; set; } = "";
   public string? age { get; set; } = "";
   public string name
   {
      get; set;
   }
   public decimal price
   {
      get; set;
   }
   public int weight
   {
      get; set;
   }
   public int calories
   {
      get; set;
   }
   public decimal fat
   {
      get; set;
   }
   public decimal carbs
   {
      get; set;
   }
   public decimal protein
   {
      get; set;
   }
   public string time_consumed
   {
      get; set;
   }
   public DateTime date_consumed
   {
      get; set;
   }
   public string type
   {
      get; set;
   }
   public string favorite
   {
      get; set;
   }
   public string procedence
   {
      get; set;
   }

}
