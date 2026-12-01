using Microsoft.AspNetCore.Mvc;
using MealOrderCollection.Models;
using System;
using System.Linq;

namespace MealOrderCollection.Controllers
{
    public class HomeController : Controller
    {
        // Displays the home page with cafeteria info and only the collected meal orders
        public IActionResult Index()
        {
            // Pass the cafeteria name and today's date to the view using ViewBag
            ViewBag.CafeteriaName = "Sakarya University Cafeteria";
            ViewBag.CurrentDate = DateTime.Now.ToString("dd.MM.yyyy");

            // Filter the list to get only collected meal orders
            var collectedOrders = Repository.Orders.Where(o => o.Collected == true).ToList();

            // Store the number of collected orders in ViewData
            ViewData["CollectedCount"] = collectedOrders.Count;

            // Send the filtered list to the Home view
            return View(collectedOrders);
        }

        // Displays the list of all meal orders
        public IActionResult AllOrders()
        {
            // Get all 20 meal orders from the repository
            var allOrders = Repository.Orders.ToList();

            // Pass the total number of meal orders to the view using ViewBag
            ViewBag.TotalOrdersCount = allOrders.Count;

            // Send all meal orders to the AllOrders view
            return View(allOrders);
        }

        // Takes an Order ID as a route parameter and shows the collection details of that order
        [HttpGet]
        public IActionResult OrderDetails(string ID)
        {
            // Find the meal order that matches the given Order ID parameter
            var order = Repository.Orders.FirstOrDefault(o => o.OrderID.Equals(ID, StringComparison.OrdinalIgnoreCase));

            // Send the found order to the OrderDetails view
            return View(order);
        }

        // Displays the form page where a student can enter an Order ID to collect a meal
        [HttpGet]
        public IActionResult Collection()
        {
            return View();
        }

        // Receives the submitted Order ID via Model Binding and updates the order status
        [HttpPost]
        public IActionResult Collection(MealOrder inputOrder)
        {
            // Check if the user submitted an empty Order ID
            if(inputOrder == null || string.IsNullOrWhiteSpace(inputOrder.OrderID))
            {
                ViewBag.ErrorMessage = "Please enter a valid Order ID!";

                return View();
            }

            // Search for the meal order in the repository (case-insensitive)
            var order = Repository.Orders.FirstOrDefault(o => o.OrderID.Equals(inputOrder.OrderID.Trim(), StringComparison.OrdinalIgnoreCase));

            // Case 1: No order exists with the entered Order ID
            if(order == null)
            {
                ViewBag.ErrorMessage = $"Order with ID '{inputOrder.OrderID}' wasn't found!";
                return View();
            }

            // Case 2: The meal order was already collected earlier
            if (order.Collected)
            {
                ViewBag.ErrorMessage = $"Order '{order.OrderID}' ({order.MealName} for {order.StudentName}) has already been collected on {order.CollectedAt?.ToString("dd.MM.yyyy HH:mm")}!";
                return View();
            }

            // Case 3: Valid order found and not collected yet -> Update status and collection time
            order.Collected = true;
            order.CollectedAt = DateTime.Now;

            // Pass success message and updated order info to the view via ViewBag
            ViewBag.SuccessMessage = $"Meal order '{order.OrderID}' has been successfully collected!";
            ViewBag.CollectedOrder = order;

            return View();
        }
    }
}