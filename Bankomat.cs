    class BankAccount
    {
        private decimal balance; // konto saldo
        public decimal Balance => balance; // read-only property

// sätt in pengar
    public void Deposit(decimal amount)
    {
        if (amount > 0) balance += amount;
        else Console.WriteLine("Beloppet måste vara större än 0.");
    }
    
// ta ut pengar
    public bool Withdraw(decimal amount) // returns true if successful
    {
        if (amount <= 0)
        {
            Console.WriteLine("Ogiltigt belopp.");
            return false;
        }

        if (amount > balance)
        {
            Console.WriteLine("Saldo otillräckligt.");
            return false;
        }

        balance -= amount;
        return true;
    }
    }

    class Person
    {
        public string Name { get; } // full name
        public string Personnummer { get; } // personal number

        public Person(string name, string personnummer)
        {
            Name = name;
            Personnummer = personnummer;
        }
    }

    class Customer
    {
        private const string PinCode = "1234"; // Pin code for authentication
        public Person Person { get; }
        public BankAccount Account { get; }

        public Customer(Person person)
        {
            Person = person;
            Account = new BankAccount();
        }

// authenticate using pin code
    public bool Authenticate(string pin) => pin == PinCode;
    }

    class Program
    {
        static void Main()
        {
            Customer customer = new Customer(new Person("Dalmar", "20010101-1234"));

            int attempts = 0;
            bool authenticated = false;
            
            // Inloggningsloop med max 3 försök
        while (attempts < 3 && !authenticated)
        {
            Console.Write("Ange PIN: ");
            string inputPin = Console.ReadLine();

            if (customer.Authenticate(inputPin))
            {
                authenticated = true;
            }
            else
            {
                attempts++;
                Console.WriteLine("Fel PIN-kod. Försök igen.");
            }
        }

            if (!authenticated)
            {
                Console.WriteLine("För många försök. Programmet avslutas.");
                return;
            }

            int choice;
            do
            {
                Console.WriteLine("\n1. Sätt in pengar\n2. Ta ut pengar\n3. Visa saldo\n4. Avsluta");
                Console.Write("Välj: ");
                int.TryParse(Console.ReadLine(), out choice);

                switch (choice)
                {
                    case 1:
                        Console.Write("Belopp att sätta in: "); // Sätt in pengar
                        if (decimal.TryParse(Console.ReadLine(), out decimal deposit)) // konvertera till decimal
                            customer.Account.Deposit(deposit);  
                        break;

                    case 2:
                        Console.Write("Belopp att ta ut: "); //Ta ut pengar
                        if (decimal.TryParse(Console.ReadLine(), out decimal withdraw)) // konvertera till decimal
                            customer.Account.Withdraw(withdraw);
                        break;

                    case 3:
                        Console.WriteLine($"Saldo: {customer.Account.Balance} SEK"); // Visa saldo
                        break;

                    case 4:
                        Console.WriteLine("Hej då!"); // Avsluta
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val. Försök igen."); // ogiltigt val
                        break;
                }
            } while (choice != 4); // loop until exit
        }
    }
