//Smart ATM Stimulation
int correctAccount = 0477754940;
int correctPin = 2030;
int attempts = 0;
bool isloggedIn = false;




while (attempts < 3)
{
    Console.WriteLine("$ Please enter account number");
    int AccountNumber = int.Parse(Console.ReadLine());
    Console.WriteLine($"Enter Pin");
    int Pin = int.Parse(Console.ReadLine());

    if ( AccountNumber == correctAccount && Pin == correctPin)
    {
        Console.WriteLine($"Login successful!");
        isloggedIn = true;
        break;
    }
    else
    {
        Console.WriteLine($"Invalid input, please try again { 3 - attempts}");
    }
}

if (!isloggedIn)
{
    Console.WriteLine("Too many failed attempts. Session locked");
}



//Menu Options
bool running = true;
while (running)
{
    Console.WriteLine("\n ..MENU..");
    Console.WriteLine("1. Deposit");
    Console.WriteLine("2. Withdraw");
    Console.WriteLine("Check Balance");
    Console.WriteLine("4. Exit");
    
Console.WriteLine($"Select an option:");    
string input = Console.ReadLine();

if (!int.TryParse(input, out int option))
{
    Console.WriteLine("Invalid input, Numbers only");
}

// Deposit
double balance = 0
double totalDeposit = 0
double totalWithdrawal = 0;
int withdrawalCount = 0
int transactionCount = 0    
    
    switch (option)
    {
        case 1: 
            Console.WriteLine($"Enter amount:");
            if (double.TryParse(Console.ReadLine(), out double deposit) && deposit > 0)
            {
                balance += deposit;
                totalDeposit += deposit;
                Console.WriteLine($"Transaction successful, Your balance is {balance}");
            }
            else
            {
                Console.WriteLine($"Invalid amount");
            }

            break;
       
        //Withdrawal
            
        case 2: 
            if (withdrawalCount >= 3)
            {
                Console.WriteLine($"Withdrawal limit reached.");
                break;

            }
            Console.WriteLine($"Enter amount:");
            if (double.TryParse(Console.ReadLine(), out double withdraw) && withdraw > 0)
            {
                if (withdraw <= balance)
                {
                    balance -= withdraw;
                    totalWithdrawal += withdraw;
                    Console.WriteLine($"Withdrawal successful, Your balance is {balance}");
                }
                else
                {
                    Console.WriteLine($"Insufficient balance");
                }
            }
            else
            {
                Console.WriteLine($"Invalid amount");
            }

            break;
        
        //Check Balance
        case 3:
            Console.WriteLine($"Current balance: {balance}");
            break;
        
        //Exit
        case 4:
            Console.WriteLine($"Thank you for choosing smart ATM!");
            running = false;
            break;
        
        case 999:
            Console.WriteLine("\n ..ADMIN SUMMARY..");
            Console.WriteLine($"Total deposit:  {totalDeposit}");
            Console.WriteLine($"Total withdrawal: {totalWithdrawal}");
            Console.WriteLine($"Number of Transactions: {transactionCount}");
            break;
        default:
            Console.WriteLine("Invalid option");
            break;
    }
} 
