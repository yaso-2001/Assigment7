List <string> names = new List<string>();
while(true)
{
    Console.WriteLine("press 1 to add a name \npress 2 to remove a name \npress 3 to display all names ");
    int choice = int.Parse(Console.ReadLine());
    switch (choice)
    {
        case 1:
            Console.Write("Enter a name : ");
            string studentname = Console.ReadLine();
            names.Add(studentname);
            break;
        case 2:
            Console.WriteLine("Enter the index of the name to remove : ");
            int indexToRemove = int.Parse(Console.ReadLine());
            names.RemoveAt(indexToRemove);
            break;
        case 3:
            Console.WriteLine("You entered the following names : ");
            foreach (string n in names)
            {
                Console.WriteLine(n);
            }
            break;
        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}
