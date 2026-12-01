 using System;

namespace MealOrderCollection.Models;

// Model class that represents a single meal order in the cafeteria
public class MealOrder
{
    // Unique ID of the meal order
    public string? OrderID { get; set; }

    // Full name of the student who owns the order
    public string? StudentName { get; set; }

    // Name of the ordered meal menu
    public string? MealName { get; set; }

    // Shows whether the meal has been collected or not
    public bool Collected { get; set; }

    // Stores the date and time when the meal was collected
    public DateTime? CollectedAt { get; set; }
}