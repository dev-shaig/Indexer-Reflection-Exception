namespace Indexer__Reflection__Exception
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region exception practice

            //try
            //{
            //    int[] nums = new int[10];
            //    nums[10] = 1;

            //    int a = 5;
            //    int b = 0;

            //    Console.WriteLine(a / b);

            //}

            //catch (DivideByZeroException ex1)
            //{
            //    Console.WriteLine(ex1.Message);
            //}
            //catch(IndexOutOfRangeException ex2)
            //{
            //    Console.WriteLine(ex2.Message);
            //}
            //catch (Exception ex3)
            //{
            //    Console.WriteLine(ex3.Message);
            //}
            //finally
            //{
            //    Console.WriteLine("Execution completed.");
            //}

            //try
            //{
            //    int a = 7;
            //    int c = 0;

            //    if (c == 0)
            //    {
            //        throw new DivideException("Custom Divide Exception: Division by zero is not allowed.");
            //    }
            //    else
            //    {
            //        Console.WriteLine(a / c);
            //    }

            //}

            //catch(Exception e)
            //{
            //    Console.WriteLine(e.Message);
            //}

            //List<string> names = new List<string> { "Alice", "Bob", "Charlie" };
            //var result = FindName(names, "David");

            //if (result)
            //{
            //    Console.WriteLine("Found");

            //}
            //else
            //{
            //    throw new NotFoundedException("Custom Not Found Exception: Name not found in the list.");
            //}


            //try
            //{

            //}
            //catch (UserNotFoundException ex)
            //{
            //    Console.WriteLine($"Xəta: {ex.Message}");
            //}
            //catch (InvalidPasswordException ex)
            //{
            //    Console.WriteLine($"Xəta: {ex.Message}");
            //}
            //catch (UnauthorizedAccessException ex)
            //{
            //    Console.WriteLine($"Xəta: {ex.Message}");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Gözlənilməz xəta baş verdi: {ex.Message}");
            //}



            #endregion

            #region exception task

            var login = new LoginCheck();

            try
            {
                Console.Write("Username daxil edin: ");
                string username = Console.ReadLine();

                Console.Write("Password daxil edin: ");
                string password = Console.ReadLine();

                login.LoginChecker(username, password);
            }
            catch (UserNotFoundException ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
            catch (InvalidPasswordException ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }




            #endregion
        }
        #region exception practice
        //public static List<string> FindName(List<string> names, string searchName)
        //{
        //    if (names.Contains(searchName))
        //    {
        //        return true
        //    }

        //    return false;
        //}
        #endregion
    }
}
