
namespace Studentmanagment;

internal class Program
{
    static void Main(string[] args)
    {
        Student[] students = new Student[0];
    repeat:
        Console.WriteLine("---Student Management ---");
        Console.WriteLine("1. Yeni telebe elave et");
        Console.WriteLine("2. Telebe sil");
        Console.WriteLine("3. Telebeye qiymet elave et");
        Console.WriteLine("4. Bütün telebeleri goster");
        Console.WriteLine("5. Çıxış");
        Console.Write("Seciminizi daxil edin (1-5):");
        int choice = Convert.ToInt32(Console.ReadLine());


        switch (choice)
        {
            case 1:
                //Yeni telebenin elave edirik
                Console.Write("Telebenin adini daxil edin:");
                string name = Console.ReadLine();
                Console.Write("Telebenin soyadini daxil edin:");
                string surname = Console.ReadLine();
                Student newStudent = new Student(name, surname);

                Student[] newArray = new Student[students.Length + 1];//Evvelce kohne arrayin olcusunden 1 artiq array yaradirig
                for (int i = 0; i < students.Length; i++)
                {
                    newArray[i] = students[i]; // kohne arraydaki telebeleri yeni arraya kocururuk
                }
                newArray[newArray.Length - 1] = newStudent;//yeni telebeni arraya elave edirik
                students = newArray;

                Console.WriteLine("Yeni telebe elave olundu!");
                goto repeat;

            case 2:
                // Array-dan telebeni silirk
                Console.Write("Silinecek telebenin id-sini daxil edin:");
                int idDelete = Convert.ToInt32(Console.ReadLine()); //Userden id aliriq

                Student[] afterDeleted = new Student[students.Length - 1]; // yeni arrayi 1 vahid az olaraq yaradiriq(telebeni sildiyimiz ucun)
                int j = 0;
                bool found = false;
                for (int i = 0; i < students.Length; i++)
                {
                    if (idDelete == students[i].Id) // Id -e uygun telebe olub olmadigini yoxluyur varsa o telebeni kecir(continue ile)
                    {
                        found = true;
                        continue;
                    }
                    if (j < afterDeleted.Length) // silinmeyen telebeleri yeni arraya elave edirik
                    {
                        afterDeleted[j++] = students[i];
                    }

                }
                if (found)
                {
                    students = afterDeleted;
                    Console.WriteLine("Telebe silindi!");
                }
                else
                {
                    Console.WriteLine("Bu id- e aid telebe tapilmadi");
                }
                goto repeat;


            case 3:
                // Telebeye qiymet elave et
                Console.Write("Telebenin id-sini daxil et:");
                int getId = Convert.ToInt32(Console.ReadLine());

                Student getStudent = null; // id ile muraciet etdiyimiz telebeni bu variable -a menimsedecik

                for (int i = 0; i < students.Length; i++)
                {
                    if (getId == students[i].Id)
                    {
                        getStudent = students[i];  // axtardigimiz id e uygun telebeni tapirig ve variabla -a menimsedirik
                        break;
                    }
                }
                if (getStudent != null)
                {
                    Console.Write("Elave edeceyin qiymeti yaz:");  //eger variable miz bos deyilse(yeni axtardigimiz id ile match olunan telebe tapildisa)
                                                                   //qiymetimizi yazirig
                    int point = Convert.ToInt32(Console.ReadLine());


                    int[] newGrades = new int[getStudent.Grades.Length + 1];  // qiymetimizi yazacagimiz yeni arrayimizi yaradiriq

                    for (int i = 0; i < getStudent.Grades.Length; i++)
                    {
                        newGrades[i] = getStudent.Grades[i];
                    }

                    newGrades[newGrades.Length - 1] = point; //point -i array-a elave ediyore
                    getStudent.Grades = newGrades;

                    Console.WriteLine("Qiymet elave olundu!");
                }
                else
                {
                    Console.WriteLine("Bele telebe yoxdu burda!");
                    goto repeat;
                }
                goto repeat;


            case 4:
                // Bütün telebeleri goster
                Console.WriteLine("Butun telebeler:");
                for (int i = 0; i < students.Length; i++)
                {
                    students[i].ShowInfo();  //students arrayindaki her bir studente ShowInfo methodunu tetbiq ediyore
                }
                goto repeat;

            case 5:
                // Çıxış
                Console.WriteLine("Sistemden cixildi. BYE BYE!");
                break;
            default:
                Console.WriteLine("Secim yanlisdir!");
                goto repeat;

        }



    }
}
/* Task
--- Student Management --- 
İstifadəçi rəqəmi daxil etdikdə müvafiq əməliyyat icra olunsun.
1. Yeni tələbə əlavə et 2. Tələbə sil 
3. Tələbəyə qiymət əlavə et 4. Bütün tələbələri göstər
5. Çıxış
💡 Qeyd:
Bütün əməliyyatlar array üzərində aparılmalıdır.
Yeni tələbə və qiymət əlavə ediləndə
Kodunuzu səliqəli şəkildə yazın və şərhlərlə(comment) izah edin.
Əlavə bal üçün menyu təkrarı (goto və ya while ilə) işlək vəziyyətdə olmalıdır.
*/