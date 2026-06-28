using System;
using System.IO;

class SimpleNotes
{
    static void Main()
    {
        Console.WriteLine("Simple Notes Application");
        Console.WriteLine("1 - Write a Note");
        Console.WriteLine("2 - View All Notes");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.WriteLine("Enter your note:");
            string note = Console.ReadLine();

            Console.WriteLine("Enter the folder path where you want to save (e.g., C:\\Users\\YourName\\Desktop):");
            string folderPath = Console.ReadLine();

            if (!Directory.Exists(folderPath))
            {
                Console.WriteLine("Folder does not exist. Note not saved.");
                return;
            }

            string fileName = "note_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
            string fullPath = Path.Combine(folderPath, fileName);

            File.WriteAllText(fullPath, note);
            Console.WriteLine("Note saved successfully as " + fullPath);
        }
        else if (choice == "2")
        {
            Console.WriteLine("Enter the folder path where notes are saved:");
            string folderPath = Console.ReadLine();

            if (!Directory.Exists(folderPath))
            {
                Console.WriteLine("Folder does not exist.");
                return;
            }

            string[] files = Directory.GetFiles(folderPath, "note_*.txt");

            if (files.Length > 0)
            {
                Console.WriteLine("Saved Notes:");
                foreach (var file in files)
                {
                    Console.WriteLine("--- " + Path.GetFileName(file) + " ---");
                    Console.WriteLine(File.ReadAllText(file));
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("No notes found in this folder.");
            }
        }
        else
        {
            Console.WriteLine("Invalid option.");
        }
    }
}
