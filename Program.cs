using static linq_1.DataSources.Source;

static void Print<T>(IEnumerable<T> enumerable) =>
    enumerable.ToList().ForEach(item => Console.WriteLine(item));

// 1. Get top 3 most expensive products
Console.WriteLine("============ Question 1 ============\n");

var top3 = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
Print(top3);

// 2. show page 2 of products, with page size = 5
Console.WriteLine("\n============ Question 2 ============\n");

const int PageSize = 5;
var page2 = ProductList.Skip(PageSize).Take(PageSize);
Print(page2);

// 3. Take products from the list as long as Their UnitPrice is less than
// $25 (list is ordered by price).
Console.WriteLine("\n============ Question 3 ============\n");

var cheapProducts = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
Print(cheapProducts);

// 4. Check if ALL products in the "Seafood" category are in stock
Console.WriteLine("\n============ Question 4 ============\n");

Console.WriteLine(
    "All Seafood in stock: "
        + ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0)
);

// 5. Check if the ID list contains 9
Console.WriteLine("\n============ Question 5 ============\n");

int[] ids = { 3, 9, 13, 18 };
Console.WriteLine("ids contains 9? " + ids.Contains(9));

// 6. Group all products by Category and print each group with its
// product count.
Console.WriteLine("\n============ Question 6 ============\n");

var groupedPyCat = ProductList.GroupBy(p => p.Category);

foreach (var group in groupedPyCat)
{
    Console.WriteLine($"Category: {group.Key}");
    Console.WriteLine($"Count: {group.Count()}");
    Console.WriteLine("Products:");

    Print(group);
}

// 7. Group products by Category and project only product names per
// group
Console.WriteLine("\n============ Question 7 ============\n");

var namesPyCat = ProductList.GroupBy(p => p.Category, p => p.ProductName);

foreach (var group in namesPyCat)
{
    Console.WriteLine($"Category: {group.Key}");
    Console.WriteLine($"Count: {group.Count()}");
    Console.WriteLine("Products:" + string.Join(", ", group));
}

// 8. Find all categories that have MORE THAN 3 products
Console.WriteLine("\n============ Question 8 ============\n");

var largeCategories = ProductList
    .GroupBy(p => p.Category)
    .Where(g => g.Count() > 3)
    .Select(g => g.Key);

Console.WriteLine("Large Categories:" + string.Join(", ", largeCategories));

// 9. Using QUERY SYNTAX, group customers by Country, and for each
// group select { Country, Count, TotalOrderValue }.
Console.WriteLine("\n============ Question 9 ============\n");

var customersByCountry =
    from customer in CustomerList
    group customer by customer.Country into g
    select new
    {
        Country = g.Key,
        Count = g.Count(),
        TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total)),
    };

Print(customersByCountry);

// 10. Calculate the total number of units in stock across all products
Console.WriteLine("\n============ Question 10 ============\n");

Console.WriteLine("Total Units: " + ProductList.Sum(p => p.UnitsInStock));

// 11. Find the CHEAPEST and MOST EXPENSIVE product prices
Console.WriteLine("\n============ Question 11 ============\n");

Console.WriteLine("\nCheapest: " + ProductList.Min(p => p.UnitPrice));
Console.WriteLine("Most Expensive: " + ProductList.Max(p => p.UnitPrice));

// 12. Get a distinct list of all product categories
Console.WriteLine("\n============ Question 12 ============\n");

var distinctList = ProductList.Select(p => p.Category).Distinct();
Print(distinctList);

// 13. find product IDs that are in setA but NOT in setB
Console.WriteLine("\n============ Question 13 ============\n");

int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
int[] setB = { 3, 6, 9, 12, 15, 13 };

Print(setA.Except(setB));

// 14. Find countries that appear in list1 but NOT in list2
// (case-insensitive).
Console.WriteLine("\n============ Question 14 ============\n");

string[] list1 = { "Germany", "France", "UK", "Spain" };
string[] list2 = { "france", "SPAIN", "Italy" };

Print(list1.Except(list2, StringComparer.OrdinalIgnoreCase));

// 15. Build a Dictionary<int, Product> keyed by ProductID. Then
// retrieve and print the product with ID = 18.
Console.WriteLine("\n============ Question 15 ============\n");

var productsDic = ProductList.ToDictionary(p => p.ProductID);

Console.WriteLine(productsDic[18]);

// 16. Get the first product whose price is greater than $50.
Console.WriteLine("\n============ Question 16 ============\n");

Console.WriteLine(ProductList.FirstOrDefault(p => p.UnitPrice > 50));

// 17. Try to get the first product with a price > $500. it returns null
// instead of throwing.
Console.WriteLine("\n============ Question 17 ============\n");

Console.WriteLine(ProductList.FirstOrDefault(p => p.UnitPrice > 500));

// 18. Generate a multiplication table row for 7
Console.WriteLine("\n============ Question 18 ============\n");

var sevens = Enumerable.Range(1, 12).Select(n => n * 7);
Print(sevens);

// 19. Generate even numbers between 1 and 30.
Console.WriteLine("\n============ Question 19 ============\n");

var evens = Enumerable.Range(1, 30).Where(n => n % 2 == 0);
Print(evens);

// 20. Concatenate the first 3 product names with the first 3
// customer company names into a single sequence.
Console.WriteLine("\n============ Question 20 ============\n");

var sequence = ProductList
    .Take(3)
    .Select(p => p.ProductName)
    .Concat(CustomerList.Take(3).Select(c => c.CompanyName));

Print(sequence);

// 21. Pair each product with a customer (by position) and produce
// a string "ProductName sold to CompanyName".
Console.WriteLine("\n============ Question 21 ============\n");

var pairs = ProductList.Zip(CustomerList, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");

Print(pairs);
