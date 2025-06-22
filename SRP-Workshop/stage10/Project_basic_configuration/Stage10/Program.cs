using Stage10;
using Stage10.Constants;

class Program
{
    static void Main(string[] args)
    {
        const string LEAVE_EMAIL = "1";
        string login;
        string password;

        Access access = new Access(
            new List<User> { new User("mkc@gmail.com", "12345") }
        );

        while (true)
        {
            Console.WriteLine("-----------------------");
            Console.WriteLine("Menu");
            Console.WriteLine("1 Show all users");
            Console.WriteLine("2 Registration new user");
            Console.WriteLine("3 Login");
            Console.WriteLine("4 Exit");
            Console.Write("Make your choice > ");

            string userInput = Console.ReadLine();

            switch (userInput)
            {
                case "1":
                    Console.WriteLine("List of users");
                    Console.WriteLine(access);
                    break;
                case "2":
                    Console.WriteLine("Registration of new user");
                    Console.Write("Enter your login > ");
                    login = Console.ReadLine();

                    if (access.IsLoginInvalid(login))
                    {
                        Console.WriteLine("Your login cannot use @ or space symbol");
                        break;
                    }
                    else if (access.IsLoginWithoutPostfixExists(login))
                    {
                        Console.WriteLine("Your login is already used");
                        break;
                    }

                    Console.Write("Enter your password > ");
                    password = Console.ReadLine();

                    if (access.IsPasswordContainsSpaces(password))
                    {
                        Console.WriteLine("Your password cannot contain space symbol");
                        break;
                    }
                    else if (!access.IsPasswordLongerThanMinLength(password))
                    {
                        Console.WriteLine($"Your password must be longer than {AccessConstants.MinPasswordLength} symbols");
                        break;
                    }

                    User user = new User(login, password);

                    if (access.AddNewUser(user))
                    {
                        Console.WriteLine("Registration completed successfully. You can now login into your email.");
                    }

                    break;
                case "3":
                    Console.WriteLine("Sign in to an account.");
                    Console.Write("Enter your login > ");
                    login = Console.ReadLine();

                    if (!access.IsLoginWithPostfixExists(login))
                    {
                        Console.WriteLine("Access to email denied. Your login is wrong");
                        break;
                    }

                    Console.Write("Enter your password > ");
                    password = Console.ReadLine();

                    var unconfirmedUser = new User(login, password);

                    if (access.IsLoginMatchesWithPassword(unconfirmedUser))
                    {
                        while (true)
                        {
                            Console.WriteLine("You got access to e-mail");
                            Console.Write($"To leave your e-mail press {LEAVE_EMAIL} > ");
                            string leave = Console.ReadLine();
                            if (leave == LEAVE_EMAIL)
                            {
                                break;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Access to email denied. Your password is wrong");
                    }
                    break;

                case "4":
                    Console.WriteLine("You left the application. Have a good day!");
                    return;
                default:
                    Console.WriteLine("Wrong choice");
                    break;
            }
        }
    }
}