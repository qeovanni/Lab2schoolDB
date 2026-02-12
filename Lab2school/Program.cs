using System;
using Lab2school.Models;
using Lab2school.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
namespace Lab2school
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("--- SKOLANS ADMINISTRATIONSSYSTEM ---\n");
                Console.WriteLine("1. Hämta personal per avdelning");
                Console.WriteLine("2. Visa alla studenter");
                Console.WriteLine("3. Visa alla aktiva kurser");
                Console.WriteLine("4. Sätt betyg på en student");
                Console.WriteLine("0. Avsluta");
                Console.Write("\nVälj ett alternativ: ");

                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        GetStaffRoleCount();
                        break;
                    case "2":
                        ShowAllStudents();
                        break;
                    case "3":
                        ShowActiveCourses();
                        break;
                    case "4":
                        SetGrade();
                        break;
                    case "0":
                        isRunning = false;
                        Console.WriteLine("Avslutar programmet...");
                        break;
                    default:
                        Console.WriteLine("Ogiltigt val, försök igen.");
                        break;
                }


                if (isRunning)
                {
                    Console.WriteLine("\nTryck på valfri tangent för att återgå till menyn...");
                    Console.ReadKey();
                }
            }
        }

        static void GetStaffRoleCount()
        {
            using (var context = new Lab2schoolDbContext())
            {
                Console.WriteLine("\n- ANTAL ANSTÄLLDA PER AVDELNING (BEFATTNING) -\n");

                var roles = context.Personals
                    .Select(p => p.Befattning)
                    .Distinct() // Rensar dubletter så att vi bara får unika befattningar
                    .ToList();

                foreach (var role in roles)
                {
                    int count = context.Personals
                        .Count(p => p.Befattning == role);

                    Console.WriteLine($"Befattning: {role,-15} | Antal: {count} st");
                }
                Console.WriteLine("-----------------------------");
            }
        }

        static void ShowAllStudents()
        {
            using (var context = new Lab2schoolDbContext())
            {
                Console.WriteLine("\n- INFORMATION OM ALLA STUDENTER -\n");

                var students = context.Students
                    .Include(s => s.Klass)
                    .Include(s => s.Betygs)
                        .ThenInclude(b => b.Kurs) // Inkluderar vilken kurs betyget hör till

                    // Sorterar först på klassnamn, om klass är null så hamnar de sist under "Övriga"
                    .OrderBy(s => (s.Klass != null) ? s.Klass.Klassnamn : "Övriga")
                    .ThenBy(s => s.Efternamn)
                    .ThenBy(s => s.Förnamn)
                    .ToList();

                foreach (var s in students)
                {
                    // Ternary operator
                    string klass = (s.Klass != null) ? s.Klass.Klassnamn : "Saknas";

                    Console.WriteLine($"Student: {s.Efternamn.ToUpper()}, {s.Förnamn}");
                    Console.WriteLine($"Klass:   {klass}");
                    Console.WriteLine("Betyg:");

                    foreach (var b in s.Betygs)
                    {
                        string kurs = (b.Kurs != null) ? b.Kurs.Kursnamn : "Okänd";

                        Console.WriteLine($"   - {kurs}: {b.Betygsvärde}");
                    }
                    Console.WriteLine("-----------------------");
                }
            }
        }

        static void ShowActiveCourses()
        {
            using (var context = new Lab2schoolDbContext())
            {
                Console.WriteLine("\n- AKTIVA KURSER -\n");

                // Hämta bara de kurser där Aktiv == true
                var activeCourses = context.Kurs
                    .Where(k => k.Aktiv == true)
                    .ToList();

                foreach (var course in activeCourses)
                {
                    Console.WriteLine(course.Kursnamn);
                }

                Console.WriteLine("---------------------");
            }
        }

        static void SetGrade()
        {
            using (var context = new Lab2schoolDbContext())
            {
                Console.WriteLine("\n- SÄTT BETYG PÅ EN STUDENT -\n");

                Console.Write("Student ID: ");
                int studentId = int.Parse(Console.ReadLine());

                Console.Write("Kurs ID: ");
                int kursId = int.Parse(Console.ReadLine());

                Console.Write("Betyg (A-F): ");
                string gradeValue = Console.ReadLine();

                using (var transaction = context.Database.BeginTransaction())
                {
                    try
                    {
                        var newGrade = new Betyg
                        {
                            StudentId = studentId,
                            KursId = kursId,
                            Betygsvärde = gradeValue,
                            Datum = DateOnly.FromDateTime(DateTime.Now)
                        };

                        context.Betygs.Add(newGrade);
                        context.SaveChanges();

                        // Om allt gick bra -> Spara permanent
                        transaction.Commit();
                        Console.WriteLine("Klart! Betyget har sparats.");
                    }
                    catch (Exception)
                    {
                        // Om något gick fel -> Ångra allt
                        transaction.Rollback();
                        Console.WriteLine("Fel! Inget sparades. Kontrollera att inmatning stämmer");
                    }
                }
            }
        }
    }
}