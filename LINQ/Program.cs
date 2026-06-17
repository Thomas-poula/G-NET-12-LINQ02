//using static LINQ.DataSources.Source;
namespace LINQ
{
	internal class Program
	{
		static void Main(string[] args)
		{
			#region Q1
			var resultQ1 = products.OrderByDescending(p => p.UnitPrice)
								   .Take(3);
			#endregion

			#region Q2
			var resultQ2 = products.Skip(5)
								   .Take(5);
			#endregion

			#region Q3
			var resultQ3 = products.OrderBy(p => p.UnitPrice)
								   .TakeWhile(p => p.UnitPrice < 25);
			#endregion

			#region Q4
			var resultQ4 = products.Where(p => p.Category == "Seafood")
								   .All(p => p.UnitsInStock > 0);
			#endregion

			#region Q5
			int[] ids = { 3, 9, 13, 18 };
			bool resultQ5 = ids.Contains(9);
			#endregion

			#region Q6
			var resultQ6 = products.GroupBy(p => p.Category)
								   .Select(g => new
								   {
									   Category = g.Key,
									   Count = g.Count()
								   });
			#endregion

			#region Q7
			var resultQ7 = products.GroupBy(p => p.Category)
								   .Select(g => new
								   {
									   Category = g.Key,
									   Products = g.Select(p => p.ProductName)
								   });
			#endregion

			#region Q8
			var resultQ8 = products.GroupBy(p => p.Category)
								   .Where(g => g.Count() > 3)
								   .Select(g => g.Key);
			#endregion

			#region Q9
			var resultQ9 = from c in customers
						   group c by c.Country into g
						   select new
						   {
							   Country = g.Key,
							   Count = g.Count(),
							   TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
						   };
			#endregion

			#region Q10
			var resultQ10 = products.Sum(p => p.UnitsInStock);
			#endregion

			#region Q11
			var minPrice = products.Min(p => p.UnitPrice);
			var maxPrice = products.Max(p => p.UnitPrice);
			#endregion

			#region Q12
			var resultQ12 = products.Select(p => p.Category)
									.Distinct();
			#endregion

			#region Q13
			int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
			int[] setB = { 3, 6, 9, 12, 15, 13 };

			var resultQ13 = setA.Except(setB);
			#endregion

			#region Q14
			string[] list1 = { "Germany", "France", "UK", "Spain" };
			string[] list2 = { "france", "SPAIN", "Italy" };

			var resultQ14 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
			#endregion

			#region Q15
			var dict = products.ToDictionary(p => p.ProductID);

			var product = dict[18];
			Console.WriteLine(product.ProductName);
			#endregion

			#region Q16
			var resultQ16 = products.First(p => p.UnitPrice > 50);
			#endregion

			#region Q17
			var resultQ17 = products.FirstOrDefault(p => p.UnitPrice > 500);
			#endregion

			#region Q18
			var resultQ18 = Enumerable.Range(1, 10)
									  .Select(i => 7 * i);
			#endregion

			#region Q19
			var resultQ19 = Enumerable.Range(1, 30)
									  .Where(n => n % 2 == 0);
			#endregion

			#region Q20
			var resultQ20 = products.Take(3).Select(p => p.ProductName)
									.Concat(customers.Take(3).Select(c => c.CompanyName));
			#endregion

			#region Q21
			var resultQ21 = products.Zip(customers, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");
			#endregion
		}
	}
}
