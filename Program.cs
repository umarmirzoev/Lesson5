//1
//?????????
//2
// var words = new List<string>{"apple", "banana", "pear", "kiwi", "apricot", "plum"};
// var e = words.Where( w=> w.StartsWith("a")).OrderBy(w => w.Length).Select(w => new 
// {
//   Word = w,
//   Length = w.Length
// }
// );
// foreach( var w in e)
// {
//     System.Console.WriteLine($"{w.Word}");
// }
//3
   var s1 = new Student { Id = 1, FullName = "Anna Kowalska", Age = 20, GPA = 4.5 };
   var s2 = new Student { Id = 2, FullName = "Jan Nowak", Age = 22, GPA = 3.8 };
   var s3 = new Student { Id = 3, FullName = "Maria Wiśniewska", Age = 19, GPA = 4.9 };
   var s4 =  new Student { Id = 4, FullName = "Piotr Zieliński", Age = 23, GPA = 3.2 };
   var s5 = new Student { Id = 5, FullName = "Katarzyna Lewandowska", Age = 21, GPA = 4.1 };
var students = new List<Student>(){s1,s2,s3,s4,s5};
// var p = students.Where(p => p.Age > 18 && p.GPA > 3.5).OrderBy(a => a.GPA);
// foreach(var a in p)
// {
//     System.Console.WriteLine($"{a.FullName}, {a.GPA}");
// }
//4
// var top = students.OrderByDescending( a => a.GPA).FirstOrDefault();
// foreach( var p in top)
// {
//     System.Console.WriteLine($"{p.FullName}, {p.GPA}");
// }
//5
// var av = students.Count(s => s.Age<18);
// var am  = students.Count(s=>s.Age >=18 && s.Age <=25);
//  var ver =students.Count( s=>s.Age>25);
//  foreach( var a in students)
// {
//     System.Console.WriteLine(students);
// }
//6
// var citiesA = new[] { "Dushanbe", "Khujand", "Bokhtar" };
// var citiesB = new[] { "Khujand", "Istaravshan", "Dushanbe" };

// var uniq = citiesA.Union(citiesB);
// var ui =  citiesA.Intersect(citiesB);
// var ii = citiesA.Except(citiesB);
// foreach( var i in ii )
// {
//     System.Console.WriteLine(ii);
// }
//7
//  var to = orders.Where(o => o.IsPaid).Sum(o => o.Amount);
//    var co= orders.Count(o => !o.IsPaid);
//    foreach(var i in s)
// {
//     System.Console.WriteLine(i);
// }
//8


public class Order
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; } 
}
class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public int Age { get; set; }
    public double GPA { get; set; }
}