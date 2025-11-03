

namespace Studentmanagment;

class Student
{
    private static int _defaultIdSet = 0;
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public int[] Grades { get; set; }

    public Student(string name, string surname)
    {
        Id = _defaultIdSet++; //Avtomatik Id deyeri vermek
        Name = name;
        Surname = surname;
        Grades = new int[0];
    }

    public void ShowInfo() //Student melumatlarini gosteren metdoumuz
    {
        Console.WriteLine($"Name: {Name}, Surname: {Surname}, Average Grade: {GetAverage()}");
    }

    public double GetAverage() //Ortalama qiymeti tapan metodumuz
    {
        if (Grades.Length == 0) // Evvelce yoxluyur ki qiymetler var ya yox
        {
            return 0;
        }
        double sum = 0;
        foreach (var grade in Grades) // arraydaki qiymetleri topluyub
                                      // sayina bolub ortalama qiymeti qaytarir
        {
            sum += grade;
        }
        return sum / Grades.Length;
    }

}

/* TASK:
Bu class aşağıdakı property-ləri saxlasın:
Id(int)
Name(string)
Surname(string)
Grades(int array)
Student class-ında aşağıdakı metodları yaradın:
ShowInfo() → tələbənin adını, soyadını və orta qiymətini göstərsin.
GetAverage() → tələbənin qiymət ortalamasını hesablasın və geri qaytarsın.

*/


