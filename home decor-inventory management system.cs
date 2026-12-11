using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Spectre.Console;

namespace HomeDecorSystem
{

    enum Role { Admin, BranchManager, Staff, Customer }
    enum OrderStatus { Pending, InProgress, Completed, Cancelled }


    class Branch
    {
        public int BranchId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public bool IsSimulated { get; set; }

        public Branch(int id, string name, string location, bool isSimulated)
        {
            BranchId = id;
            Name = name;
            Location = location;
            IsSimulated = isSimulated;
        }
    }

    class Product
    {
        public string ProductId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int BranchId { get; set; }

        public Product(string id, string name, string category, decimal price, int stock, int branchId)
        {
            ProductId = id;
            Name = name;
            Category = category;
            Price = price;
            Stock = stock;
            BranchId = branchId;
        }
    }

    class CustomOrder
    {
        public int OrderId { get; set; }
        public string CustomerUsername { get; set; }
        public string CustomerName { get; set; }
        public int BranchId { get; set; }
        public string Description { get; set; }
        public string Size { get; set; }
        public decimal EstimatedPrice { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime DateCreated { get; set; }

        public CustomOrder(int id, string username, string customerName, int branchId,
                           string description, string size, decimal estimatedPrice)
        {
            OrderId = id;
            CustomerUsername = username;
            CustomerName = customerName;
            BranchId = branchId;
            Description = description;
            Size = size;
            EstimatedPrice = estimatedPrice;
            Status = OrderStatus.Pending;
            DateCreated = DateTime.Now;
        }
    }


    class Purchase
    {
        public int PurchaseId { get; set; }
        public string CustomerUsername { get; set; }
        public string CustomerName { get; set; }
        public int BranchId { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime DateCreated { get; set; }

        public string PaymentMethod { get; set; }
        public string PaymentRef { get; set; }

        public decimal Total { get { return UnitPrice * Quantity; } }

        public Purchase(int id, string username, string customerName, int branchId,
                        string productId, string productName, int quantity, decimal unitPrice)
        {
            PurchaseId = id;
            CustomerUsername = username;
            CustomerName = customerName;
            BranchId = branchId;
            ProductId = productId;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
            DateCreated = DateTime.Now;
            PaymentMethod = "Cash (pay at branch)";
            PaymentRef = "-";
        }
    }


    abstract class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public int BranchId { get; set; }
        public abstract Role Role { get; }

        protected User(int id, string username, string password, string fullName, int branchId)
        {
            UserId = id;
            Username = username;
            Password = password;
            FullName = fullName;
            BranchId = branchId;
        }


        public abstract void ShowMenu();
    }


    class AdminUser : User
    {
        public AdminUser(int id, string username, string password, string fullName)
            : base(id, username, password, fullName, 0) { }

        public override Role Role { get { return Role.Admin; } }

        public override void ShowMenu()
        {
            while (true)
            {
                UI.Header("ADMIN MENU - " + FullName);
                Console.WriteLine("  1.  View branch information");
                Console.WriteLine("  2.  Edit branch information");
                Console.WriteLine("  3.  Manage user accounts");
                Console.WriteLine("  4.  View inventory");
                Console.WriteLine("  5.  Search products");
                Console.WriteLine("  6.  Add product");
                Console.WriteLine("  7.  Update product stock");
                Console.WriteLine("  8.  View all custom orders");
                Console.WriteLine("  9.  Update order status");
                Console.WriteLine("  10. Branch operations summary");
                Console.WriteLine("  11. Export report to text file");
                Console.WriteLine("  12. Add branch");
                Console.WriteLine("  13. View all purchases (sales)");
                Console.WriteLine("  14. Sales bar chart (last 3 years)");
                Console.WriteLine("  0.  Logout");
                int c = UI.ReadInt("Choice: ", 0, 14);
                switch (c)
                {
                    case 1: BranchService.ViewBranches(); break;
                    case 2: BranchService.EditBranch(); break;
                    case 3: AccountService.ManageAccounts(this); continue;
                    case 4: InventoryService.ViewProducts(0, "INVENTORY"); break;
                    case 5: InventoryService.SearchProducts(0); break;
                    case 6: InventoryService.AdminAddProduct(); break;
                    case 7: InventoryService.AdminUpdateStock(); break;
                    case 8: OrderService.ViewOrders(0, "CUSTOM ORDERS"); break;
                    case 9: OrderService.UpdateStatus(0); break;
                    case 10: BranchService.BranchSummary(); break;
                    case 11:
                        try
                        {
                            Console.WriteLine("Report saved to: " + DataStore.ExportReport());
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Could not export report: " + ex.Message);
                        }
                        break;
                    case 12: BranchService.AddBranch(); break;
                    case 13: PurchaseService.ViewPurchases(0, "ALL PURCHASES (SALES)"); break;
                    case 14: PurchaseService.SalesChart(0, "SALES BAR CHART - ALL BRANCHES"); break;
                    case 0: return;
                }
                UI.Pause();
            }
        }
    }

    
    class BranchManagerUser : User
    {
        public BranchManagerUser(int id, string username, string password, string fullName, int branchId)
            : base(id, username, password, fullName, branchId) { }

        public override Role Role { get { return Role.BranchManager; } }

        public override void ShowMenu()
        {
            while (true)
            {
                UI.Header("BRANCH MANAGER MENU - " + FullName + " (" + DataStore.BranchName(BranchId) + ")");
                Console.WriteLine("  1. View branch information");
                Console.WriteLine("  2. View branch inventory");
                Console.WriteLine("  3. Add product");
                Console.WriteLine("  4. Search products");
                Console.WriteLine("  5. Update stock quantity");
                Console.WriteLine("  6. View branch custom orders");
                Console.WriteLine("  7. Register custom order");
                Console.WriteLine("  8. Update order status");
                Console.WriteLine("  9. View branch purchases (sales)");
                Console.WriteLine("  10. Sales bar chart (last 3 years)");
                Console.WriteLine("  0. Logout");
                int c = UI.ReadInt("Choice: ", 0, 10);
                switch (c)
                {
                    case 1: BranchService.ViewBranchInfo(BranchId); break;
                    case 2: InventoryService.ViewProducts(BranchId, "BRANCH INVENTORY - " + DataStore.BranchName(BranchId)); break;
                    case 3: InventoryService.AddProduct(BranchId); break;
                    case 4: InventoryService.SearchProducts(BranchId); break;
                    case 5: InventoryService.UpdateStock(BranchId); break;
                    case 6: OrderService.ViewOrders(BranchId, "BRANCH CUSTOM ORDERS - " + DataStore.BranchName(BranchId)); break;
                    case 7: OrderService.RegisterOrderForCustomer(BranchId); break;
                    case 8: OrderService.UpdateStatus(BranchId); break;
                    case 9: PurchaseService.ViewPurchases(BranchId, "BRANCH PURCHASES - " + DataStore.BranchName(BranchId)); break;
                    case 10: PurchaseService.SalesChart(BranchId, "SALES BAR CHART - " + DataStore.BranchName(BranchId)); break;
                    case 0: return;
                }
                UI.Pause();
            }
        }
    }

    
    class StaffUser : User
    {
        public StaffUser(int id, string username, string password, string fullName, int branchId)
            : base(id, username, password, fullName, branchId) { }

        public override Role Role { get { return Role.Staff; } }

        public override void ShowMenu()
        {
            while (true)
            {
                UI.Header("STAFF MENU - " + FullName + " (" + DataStore.BranchName(BranchId) + ")");
                Console.WriteLine("  1. View available products");
                Console.WriteLine("  2. Search products");
                Console.WriteLine("  3. Update stock quantity");
                Console.WriteLine("  4. View branch custom orders");
                Console.WriteLine("  5. Register custom order");
                Console.WriteLine("  6. Update order status");
                Console.WriteLine("  7. View branch purchases (sales)");
                Console.WriteLine("  8. Sales bar chart (last 3 years)");
                Console.WriteLine("  0. Logout");
                int c = UI.ReadInt("Choice: ", 0, 8);
                switch (c)
                {
                    case 1: InventoryService.ViewProducts(BranchId, "AVAILABLE PRODUCTS - " + DataStore.BranchName(BranchId)); break;
                    case 2: InventoryService.SearchProducts(BranchId); break;
                    case 3: InventoryService.UpdateStock(BranchId); break;
                    case 4: OrderService.ViewOrders(BranchId, "BRANCH CUSTOM ORDERS - " + DataStore.BranchName(BranchId)); break;
                    case 5: OrderService.RegisterOrderForCustomer(BranchId); break;
                    case 6: OrderService.UpdateStatus(BranchId); break;
                    case 7: PurchaseService.ViewPurchases(BranchId, "BRANCH PURCHASES - " + DataStore.BranchName(BranchId)); break;
                    case 8: PurchaseService.SalesChart(BranchId, "SALES BAR CHART - " + DataStore.BranchName(BranchId)); break;
                    case 0: return;
                }
                UI.Pause();
            }
        }
    }

    // ---------------- CUSTOMER ----------------
    class CustomerUser : User
    {
        public CustomerUser(int id, string username, string password, string fullName)
            : base(id, username, password, fullName, 0) { }

        public override Role Role { get { return Role.Customer; } }

        public override void ShowMenu()
        {
            while (true)
            {
                UI.Header("CUSTOMER MENU - " + FullName);
                Console.WriteLine("  1. View available decorative artworks");
                Console.WriteLine("  2. Search products");
                Console.WriteLine("  3. Buy artwork");
                Console.WriteLine("  4. Submit custom artwork order");
                Console.WriteLine("  5. View my custom orders and statuses");
                Console.WriteLine("  6. View my purchases");
                Console.WriteLine("  0. Logout");
                int c = UI.ReadInt("Choice: ", 0, 6);
                switch (c)
                {
                    case 1: InventoryService.ViewProducts(0, "AVAILABLE DECORATIVE ARTWORKS", true); break;
                    case 2: InventoryService.SearchProducts(0, true); break;
                    case 3: PurchaseService.BuyProduct(this); break;
                    case 4: OrderService.SubmitOrder(this); break;
                    case 5: OrderService.ViewMyOrders(this); break;
                    case 6: PurchaseService.ViewMyPurchases(this); break;
                    case 0: return;
                }
                UI.Pause();
            }
        }
    }



    static class DataStore
    {
        public static List<Branch> Branches = new List<Branch>();
        public static List<User> Users = new List<User>();
        public static List<Product> Products = new List<Product>();
        public static List<CustomOrder> Orders = new List<CustomOrder>();
        public static List<Purchase> Purchases = new List<Purchase>();

        public static int NextBranchId = 1;
        public static int NextUserId = 1;
        public static int NextOrderId = 1001;
        public static int NextPurchaseId = 5001;

        public static User CreateUser(Role role, string username, string password, string fullName, int branchId)
        {
            User u = BuildUser(NextUserId++, role, username, password, fullName, branchId);
            Users.Add(u);
            return u;
        }

        private static User BuildUser(int id, Role role, string username, string password, string fullName, int branchId)
        {
            switch (role)
            {
                case Role.Admin: return new AdminUser(id, username, password, fullName);
                case Role.BranchManager: return new BranchManagerUser(id, username, password, fullName, branchId);
                case Role.Staff: return new StaffUser(id, username, password, fullName, branchId);
                default: return new CustomerUser(id, username, password, fullName);
            }
        }


        public static readonly string DataFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        private static string FilePath(string name)
        {
            return Path.Combine(DataFolder, name);
        }

        private static string Esc(string s)
        {
            if (s == null) return "";
            return s.Replace("\\", "\\\\").Replace("|", "\\p").Replace("\r", "").Replace("\n", "\\n");
        }

        private static string Unesc(string s)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\\' && i + 1 < s.Length)
                {
                    char n = s[++i];
                    if (n == 'p') sb.Append('|');
                    else if (n == 'n') sb.Append('\n');
                    else sb.Append(n);
                }
                else sb.Append(s[i]);
            }
            return sb.ToString();
        }

        private static string JoinFields(params string[] fields)
        {
            return string.Join("|", fields.Select(Esc));
        }

        private static string[] SplitFields(string line)
        {
            return line.Split('|').Select(Unesc).ToArray();
        }

        private static string[] ReadLines(string fileName)
        {
            string path = FilePath(fileName);
            if (!File.Exists(path)) return new string[0];
            return File.ReadAllLines(path).Where(l => l.Trim().Length > 0).ToArray();
        }

        public static void SaveAll()
        {
            try
            {
                Directory.CreateDirectory(DataFolder);
                var inv = CultureInfo.InvariantCulture;

                File.WriteAllLines(FilePath("branches.txt"), Branches.Select(b =>
                    JoinFields(b.BranchId.ToString(), b.Name, b.Location, b.IsSimulated.ToString())));

                File.WriteAllLines(FilePath("users.txt"), Users.Select(u =>
                    JoinFields(u.UserId.ToString(), u.Role.ToString(), u.Username, u.Password,
                               u.FullName, u.BranchId.ToString())));

                File.WriteAllLines(FilePath("products.txt"), Products.Select(p =>
                    JoinFields(p.ProductId, p.Name, p.Category, p.Price.ToString(inv),
                               p.Stock.ToString(), p.BranchId.ToString())));

                File.WriteAllLines(FilePath("orders.txt"), Orders.Select(o =>
                    JoinFields(o.OrderId.ToString(), o.CustomerUsername, o.CustomerName, o.BranchId.ToString(),
                               o.Description, o.Size, o.EstimatedPrice.ToString(inv), o.Status.ToString(),
                               o.DateCreated.ToString("yyyy-MM-dd HH:mm:ss", inv))));

                File.WriteAllLines(FilePath("purchases.txt"), Purchases.Select(x =>
                    JoinFields(x.PurchaseId.ToString(), x.CustomerUsername, x.CustomerName, x.BranchId.ToString(),
                               x.ProductId, x.ProductName, x.Quantity.ToString(), x.UnitPrice.ToString(inv),
                               x.DateCreated.ToString("yyyy-MM-dd HH:mm:ss", inv),
                               x.PaymentMethod, x.PaymentRef)));
            }
            catch (Exception ex)
            {
                Console.WriteLine("WARNING: Could not save data files: " + ex.Message);
            }
        }


        public static bool LoadAll()
        {
            if (!File.Exists(FilePath("users.txt"))) return false;

            try
            {
                var inv = CultureInfo.InvariantCulture;
                var branches = new List<Branch>();
                var users = new List<User>();
                var products = new List<Product>();
                var orders = new List<CustomOrder>();
                var purchases = new List<Purchase>();

                foreach (var line in ReadLines("branches.txt"))
                {
                    var f = SplitFields(line);
                    branches.Add(new Branch(int.Parse(f[0]), f[1], f[2], bool.Parse(f[3])));
                }

                foreach (var line in ReadLines("users.txt"))
                {
                    var f = SplitFields(line);
                    Role role = (Role)Enum.Parse(typeof(Role), f[1]);
                    users.Add(BuildUser(int.Parse(f[0]), role, f[2], f[3], f[4], int.Parse(f[5])));
                }

                foreach (var line in ReadLines("products.txt"))
                {
                    var f = SplitFields(line);
                    products.Add(new Product(f[0], f[1], f[2], decimal.Parse(f[3], inv),
                                             int.Parse(f[4]), int.Parse(f[5])));
                }

                foreach (var line in ReadLines("orders.txt"))
                {
                    var f = SplitFields(line);
                    var o = new CustomOrder(int.Parse(f[0]), f[1], f[2], int.Parse(f[3]),
                                            f[4], f[5], decimal.Parse(f[6], inv));
                    o.Status = (OrderStatus)Enum.Parse(typeof(OrderStatus), f[7]);
                    o.DateCreated = DateTime.ParseExact(f[8], "yyyy-MM-dd HH:mm:ss", inv);
                    orders.Add(o);
                }


                foreach (var line in ReadLines("purchases.txt"))
                {
                    var f = SplitFields(line);
                    var pu = new Purchase(int.Parse(f[0]), f[1], f[2], int.Parse(f[3]), f[4], f[5],
                                          int.Parse(f[6]), decimal.Parse(f[7], inv));
                    pu.DateCreated = DateTime.ParseExact(f[8], "yyyy-MM-dd HH:mm:ss", inv);
                    if (f.Length > 10) { pu.PaymentMethod = f[9]; pu.PaymentRef = f[10]; }
                    purchases.Add(pu);
                }


                Branches = branches;
                Users = users;
                Products = products;
                Orders = orders;
                Purchases = purchases;
                NextBranchId = Branches.Count == 0 ? 1 : Branches.Max(b => b.BranchId) + 1;
                NextUserId = Users.Count == 0 ? 1 : Users.Max(u => u.UserId) + 1;
                NextOrderId = Orders.Count == 0 ? 1001 : Orders.Max(o => o.OrderId) + 1;
                NextPurchaseId = Purchases.Count == 0 ? 5001 : Purchases.Max(x => x.PurchaseId) + 1;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("WARNING: Saved data could not be read (" + ex.Message + ").");
                Console.WriteLine("Starting with fresh sample data instead.");
                return false;
            }
        }


        public static string ExportReport()
        {
            Directory.CreateDirectory(DataFolder);
            string path = FilePath("report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
            var inv = CultureInfo.InvariantCulture;
            var lines = new List<string>();

            lines.Add("HOME DECOR INVENTORY AND CUSTOM ORDER REPORT");
            lines.Add("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", inv));
            lines.Add(new string('=', 78));
            lines.Add("");
            lines.Add("INVENTORY");
            lines.Add(new string('-', 78));
            lines.Add("Product ID".PadRight(11) + "Name".PadRight(26) + "Category".PadRight(14) +
                      "Price".PadLeft(10) + "Stock".PadLeft(7) + "  Branch");
            foreach (var p in Products.OrderBy(x => x.BranchId).ThenBy(x => x.ProductId))
                lines.Add(p.ProductId.PadRight(11) + p.Name.PadRight(26) + p.Category.PadRight(14) +
                          p.Price.ToString("N2", inv).PadLeft(10) + p.Stock.ToString().PadLeft(7) +
                          "  " + BranchName(p.BranchId));

            lines.Add("");
            lines.Add("CUSTOM ORDERS");
            lines.Add(new string('-', 78));
            foreach (var o in Orders.OrderBy(x => x.OrderId))
                lines.Add("#" + o.OrderId + " | " + o.CustomerName + " | " + BranchName(o.BranchId) + " | " +
                          o.Description + " | " + o.Size + " | PHP " + o.EstimatedPrice.ToString("N2", inv) +
                          " | " + o.Status);

            lines.Add("");
            lines.Add("PURCHASES (SALES)");
            lines.Add(new string('-', 78));
            foreach (var x in Purchases.OrderBy(y => y.PurchaseId))
                lines.Add("#" + x.PurchaseId + " | " + x.CustomerName + " | " + BranchName(x.BranchId) + " | " +
                          x.ProductName + " x" + x.Quantity + " | PHP " + x.Total.ToString("N2", inv) +
                          " | " + x.DateCreated.ToString("yyyy-MM-dd", inv));

            File.WriteAllLines(path, lines);
            return path;
        }

        public static Branch AddBranch(string name, string location, bool simulated)
        {
            var b = new Branch(NextBranchId++, name, location, simulated);
            Branches.Add(b);
            return b;
        }

        public static Branch GetBranch(int id)
        {
            return Branches.FirstOrDefault(b => b.BranchId == id);
        }

        public static string BranchName(int id)
        {
            var b = GetBranch(id);
            return b != null ? b.Name : "N/A";
        }



        public static void EnsureSalesHistory()
        {
            if (Purchases.Count >= 20 || Products.Count == 0) return;

            string[] names = { "Juan Dela Cruz", "Ana Reyes", "Mark Santos", "Liza Cruz", "Paolo Garcia", "Grace Lim" };
            int[] months = { 1, 2, 4, 5, 7, 8, 10, 11 };
            int now = DateTime.Now.Year;
            int n = 0;
            for (int yi = 0; yi < 3; yi++)
            {
                int year = now - 2 + yi;
                for (int m = 0; m < months.Length; m++)
                {
                    int month = months[m];
                    if (year == now && month > DateTime.Now.Month) month = DateTime.Now.Month;
                    var prod = Products[n % Products.Count];
                    int qty = 1 + yi + (n % 3);
                    string who = names[n % names.Length];
                    string user = n % names.Length == 0 ? "customer1" : "sample";
                    var pu = new Purchase(NextPurchaseId++, user, who, prod.BranchId,
                                          prod.ProductId, prod.Name, qty, prod.Price);
                    pu.DateCreated = new DateTime(year, month, 5 + (n % 20), 10, 30, 0);
                    Purchases.Add(pu);
                    n++;
                }
            }
        }

        public static void SeedData()
        {
            // Branches (Branch ID 1 and 2)
            AddBranch("Main Branch", "Tayud Liloan", false);
            AddBranch("Second Branch", "Lapu-lapu", false);

            CreateUser(Role.Admin, "admin", "admin123", "Business Owner", 0);
            CreateUser(Role.BranchManager, "manager1", "manager123", "Maribeth", 1);
            CreateUser(Role.Staff, "staff1", "staff123", "sheila", 1);
            CreateUser(Role.BranchManager, "manager2", "manager123", "tungtung", 2);
            CreateUser(Role.Staff, "staff2", "staff123", "sahur", 2);
            CreateUser(Role.Customer, "customer1", "cust123", "alberto", 0);


            Products.Add(new Product("P001", "School of Fish", "Sculptural wall art", 1200m, 15, 1));
            Products.Add(new Product("P002", "Mother and child", "Sculptural wall art", 2500m, 8, 1));
            Products.Add(new Product("P003", "Koi", "sculptural wall art", 1800m, 12, 1));
            Products.Add(new Product("P004", "Samurai", "Sculpture", 950m, 20, 1));
            Products.Add(new Product("P005", "Mother and Child", "Sculpture", 3200m, 4, 1));
            Products.Add(new Product("P006", "Mandala Wall Hanging", "Mandala", 1500m, 10, 1));


            Products.Add(new Product("P001", "School of Fish", "Sculptural wall art", 1200m, 6, 2));
            Products.Add(new Product("P002", "Koi", "Sculptural wall art", 1800m, 9, 2));
            Products.Add(new Product("P003", "Samurai", "Sculpture", 950m, 12, 2));

            Orders.Add(new CustomOrder(NextOrderId++, "customer1", "Juan Dela Cruz", 1,
                "Portrait of family pet on canvas", "24x36 in", 3500m));
            Orders.Add(new CustomOrder(NextOrderId++, "customer1", "Juan Dela Cruz", 1,
                "Mountain landscape for living room", "30x40 in", 4200m));
            Orders[1].Status = OrderStatus.InProgress;
        }


        public static int ChooseBranch(string prompt)
        {
            if (Branches.Count == 1) return Branches[0].BranchId;
            BranchService.ViewBranches();
            while (true)
            {
                int id = UI.ReadInt(prompt);
                if (GetBranch(id) != null) return id;
                Console.WriteLine("Branch not found.");
            }
        }
    }


    static class UI
    {

        public static void InitColors()
        {
            try { AnsiConsole.Clear(); } catch (IOException) { }
        }

        private static string SpectreColor(ConsoleColor c)
        {
            switch (c)
            {
                case ConsoleColor.Cyan: return "aqua";
                case ConsoleColor.Yellow: return "yellow";
                case ConsoleColor.Green: return "green";
                case ConsoleColor.Red: return "red";
                case ConsoleColor.Gray: return "grey";
                default: return "white";
            }
        }

        public static void Say(string text, ConsoleColor color)
        {
            AnsiConsole.MarkupLine("[" + SpectreColor(color) + "]" + Markup.Escape(text) + "[/]");
        }

        private static void Prompt(string text)
        {
            AnsiConsole.Markup("[yellow]" + Markup.Escape(text) + "[/]");
        }

        public static void Header(string title)
        {
            try { AnsiConsole.Clear(); } catch (IOException) { }
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule("[aqua bold]" + Markup.Escape(title.ToUpper()) + "[/]"));
            AnsiConsole.WriteLine();
        }


        public static void Pause()
        {
            DataStore.SaveAll();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("Press any key to continue...");
            Console.ForegroundColor = ConsoleColor.White;
            Console.ReadKey(true);
            Console.WriteLine();
        }

        public static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Prompt(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length > 0) return input;
                Say("Input cannot be empty.", ConsoleColor.Red);
            }
        }

        public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Prompt(prompt);
                int value;
                if (int.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                    return value;
                Say("Invalid number. Please try again.", ConsoleColor.Red);
            }
        }

        public static decimal ReadDecimal(string prompt, decimal min = 0)
        {
            while (true)
            {
                Prompt(prompt);
                decimal value;
                if (decimal.TryParse(Console.ReadLine(), out value) && value >= min)
                    return value;
                Say("Invalid amount. Please try again.", ConsoleColor.Red);
            }
        }

        public static string ReadPassword(string prompt)
        {
            Prompt(prompt);
            var sb = new StringBuilder();
            while (true)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) break;
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (sb.Length > 0)
                    {
                        sb.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    sb.Append(key.KeyChar);
                    Console.Write("*");
                }
            }
            Console.WriteLine();
            return sb.ToString();
        }

        private static string Truncate(string s, int max)
        {
            if (s == null) return "";
            return s.Length <= max ? s : s.Substring(0, max - 3) + "...";
        }

        
        public static void PrintTable(string title, string[] headers, List<string[]> rows, params int[] rightAlign)
        {
            var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey);
            if (title != null)
                table.Title = new TableTitle("[yellow bold]" + Markup.Escape(title) + "[/]");

            for (int i = 0; i < headers.Length; i++)
            {
                var col = new TableColumn("[aqua]" + Markup.Escape(headers[i]) + "[/]");
                if (rightAlign.Contains(i)) col.Alignment = Justify.Right;
                table.AddColumn(col);
            }

            if (rows.Count == 0)
            {
                table.AddRow("[grey]No records found.[/]");
            }
            else
            {
                foreach (var r in rows)
                    table.AddRow(r.Select(c => Markup.Escape(Truncate(c, 40))).ToArray());
            }

            AnsiConsole.Write(table);
            Say("  Total records: " + rows.Count, ConsoleColor.Green);
        }
    }


    static class PaymentService
    {
        private static readonly Random Rng = new Random();


        public static bool Pay(decimal amount, out string method, out string reference)
        {
            method = "Cash (pay at branch)";
            reference = "-";

            Console.WriteLine();
            Console.WriteLine("  PAYMENT METHOD   (total: PHP " + amount.ToString("N2") + ")");
            Console.WriteLine("  1. GCash (online)");
            Console.WriteLine("  2. Maya (online)");
            Console.WriteLine("  3. Credit / Debit card (online)");
            Console.WriteLine("  4. Online bank transfer");
            Console.WriteLine("  5. Cash (pay at the branch)");
            Console.WriteLine("  0. Cancel");
            int c = UI.ReadInt("Choice: ", 0, 5);
            if (c == 0) return false;
            if (c == 5) return true;

            string account;
            switch (c)
            {
                case 1: method = "GCash"; account = ReadMobile("GCash"); break;
                case 2: method = "Maya"; account = ReadMobile("Maya"); break;
                case 3: method = "Credit/Debit card"; account = ReadCard(); break;
                default:
                    method = "Online bank transfer";
                    account = UI.ReadNonEmpty("Bank name: ");
                    break;
            }


            string otp = Rng.Next(100000, 1000000).ToString();
            Console.WriteLine();
            Console.WriteLine("  A 6-digit verification code was sent to you.  (DEMO code: " + otp + ")");
            bool verified = false;
            for (int attempt = 1; attempt <= 3 && !verified; attempt++)
            {
                string entered = UI.ReadNonEmpty("Enter the 6-digit code: ");
                if (entered == otp) verified = true;
                else Console.WriteLine("Wrong code. Attempt " + attempt + " of 3.");
            }
            if (!verified)
            {
                Console.WriteLine("Payment failed: the code was not verified.");
                method = "Cash (pay at branch)";
                return false;
            }

            Console.Write("Processing payment");
            for (int i = 0; i < 3; i++)
            {
                System.Threading.Thread.Sleep(500);
                Console.Write(".");
            }
            Console.WriteLine();

            reference = "PAY-" + DateTime.Now.ToString("yyyyMMdd") + "-" + Rng.Next(1000, 10000);
            Console.WriteLine("Payment successful via " + method + " (" + account + ").");
            Console.WriteLine("Reference number: " + reference);
            return true;
        }

        private static string DigitsOnly(string text)
        {
            return new string((text ?? "").Where(char.IsDigit).ToArray());
        }


        private static string ReadMobile(string wallet)
        {
            while (true)
            {
                string d = DigitsOnly(UI.ReadNonEmpty(wallet + " mobile number (09XXXXXXXXX): "));
                if (d.Length == 11 && d.StartsWith("09"))
                    return d.Substring(0, 2) + "*****" + d.Substring(7);
                Console.WriteLine("Invalid number. It must be 11 digits and start with 09.");
            }
        }


        private static string ReadCard()
        {
            while (true)
            {
                string d = DigitsOnly(UI.ReadNonEmpty("Card number: "));
                if (d.Length >= 13 && d.Length <= 19)
                    return "card ending " + d.Substring(d.Length - 4);
                Console.WriteLine("Invalid card number. It must have 13 to 19 digits.");
            }
        }
    }


    static class BranchService
    {
        public static void ViewBranches()
        {
            var rows = DataStore.Branches.Select(b => new[]
            {
                b.BranchId.ToString(), b.Name, b.Location, b.IsSimulated ? "Simulated" : "Actual"
            }).ToList();
            UI.PrintTable("REGISTERED BRANCHES", new[] { "ID", "Branch Name", "Location", "Type" }, rows, 0);
        }

        public static void AddBranch()
        {
            UI.Header("Add Branch");
            string name = UI.ReadNonEmpty("Branch name: ");
            string location = UI.ReadNonEmpty("Location: ");
            Console.Write("Simulated branch? (y/n): ");
            bool sim = (Console.ReadLine() ?? "").Trim().ToLower() == "y";
            var b = DataStore.AddBranch(name, location, sim);
            Console.WriteLine("Branch '" + b.Name + "' added with ID " + b.BranchId + ".");
        }

        public static void EditBranch()
        {
            ViewBranches();
            int id = UI.ReadInt("Enter branch ID to edit (0 to cancel): ", 0);
            if (id == 0) return;
            var b = DataStore.GetBranch(id);
            if (b == null) { Console.WriteLine("Branch not found."); return; }

            Console.Write("New name [" + b.Name + "] (Enter to keep): ");
            string name = (Console.ReadLine() ?? "").Trim();
            if (name.Length > 0) b.Name = name;

            Console.Write("New location [" + b.Location + "] (Enter to keep): ");
            string loc = (Console.ReadLine() ?? "").Trim();
            if (loc.Length > 0) b.Location = loc;

            Console.WriteLine("Branch updated.");
        }

        public static void ViewBranchInfo(int branchId)
        {
            var b = DataStore.GetBranch(branchId);
            if (b == null) { Console.WriteLine("Branch not found."); return; }

            var prods = DataStore.Products.Where(p => p.BranchId == branchId).ToList();
            var rows = new List<string[]>
            {
                new[] { "Branch ID", b.BranchId.ToString() },
                new[] { "Name", b.Name },
                new[] { "Location", b.Location },
                new[] { "Type", b.IsSimulated ? "Simulated" : "Actual" },
                new[] { "Staff members", DataStore.Users.Count(u => u.BranchId == branchId && u.Role == Role.Staff).ToString() },
                new[] { "Product listings", prods.Count.ToString() },
                new[] { "Total stock units", prods.Sum(p => p.Stock).ToString() },
                new[] { "Custom orders", DataStore.Orders.Count(o => o.BranchId == branchId).ToString() }
            };
            UI.PrintTable("BRANCH INFORMATION", new[] { "Field", "Details" }, rows);
        }

        public static void BranchSummary()
        {
            var rows = DataStore.Branches.Select(b =>
            {
                var prods = DataStore.Products.Where(p => p.BranchId == b.BranchId).ToList();
                var ords = DataStore.Orders.Where(o => o.BranchId == b.BranchId).ToList();
                return new[]
                {
                    b.BranchId.ToString(),
                    b.Name,
                    prods.Count.ToString(),
                    prods.Sum(p => p.Stock).ToString(),
                    ords.Count.ToString(),
                    ords.Count(o => o.Status == OrderStatus.Pending).ToString(),
                    ords.Count(o => o.Status == OrderStatus.InProgress).ToString(),
                    ords.Count(o => o.Status == OrderStatus.Completed).ToString()
                };
            }).ToList();
            UI.PrintTable("BRANCH OPERATIONS SUMMARY",
                new[] { "ID", "Branch", "Products", "Stock", "Orders", "Pending", "In Progress", "Completed" },
                rows, 0, 2, 3, 4, 5, 6, 7);
        }
    }

    static class AccountService
    {
        public static User Login()
        {
            UI.Header("Login");
            string username = UI.ReadNonEmpty("Username: ");
            string password = UI.ReadPassword("Password: ");
            return DataStore.Users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.Password == password);
        }

        private static string AskUniqueUsername()
        {
            while (true)
            {
                string username = UI.ReadNonEmpty("Username: ");
                if (DataStore.Users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                    Console.WriteLine("Username already taken.");
                else return username;
            }
        }

        public static void RegisterCustomer()
        {
            UI.Header("Customer Registration");
            string fullName = UI.ReadNonEmpty("Full name: ");
            string username = AskUniqueUsername();
            string password = UI.ReadNonEmpty("Password: ");
            DataStore.CreateUser(Role.Customer, username, password, fullName, 0);
            Console.WriteLine("Account created. You can now log in.");
        }

        public static void CreateAccount()
        {
            UI.Header("Create Account");
            string fullName = UI.ReadNonEmpty("Full name: ");
            string username = AskUniqueUsername();
            string password = UI.ReadNonEmpty("Password: ");

            Console.WriteLine("Role: 1) Admin  2) Branch Manager  3) Staff  4) Customer");
            Role role = (Role)(UI.ReadInt("Choose role: ", 1, 4) - 1);

            int branchId = 0;
            if (role == Role.BranchManager || role == Role.Staff)
            {
                branchId = DataStore.ChooseBranch("Assign to branch ID: ");
            }

            DataStore.CreateUser(role, username, password, fullName, branchId);
            Console.WriteLine("Account '" + username + "' created as " + role + ".");
        }

        public static void ViewAccounts()
        {
            var rows = DataStore.Users.Select(u => new[]
            {
                u.UserId.ToString(), u.Username, u.FullName, u.Role.ToString(),
                u.BranchId == 0 ? "-" : DataStore.BranchName(u.BranchId)
            }).ToList();
            UI.PrintTable("USER ACCOUNTS", new[] { "ID", "Username", "Full Name", "Role", "Branch" }, rows, 0);
        }

        public static void DeleteAccount(User current)
        {
            ViewAccounts();
            int id = UI.ReadInt("Enter user ID to delete (0 to cancel): ", 0);
            if (id == 0) return;
            var u = DataStore.Users.FirstOrDefault(x => x.UserId == id);
            if (u == null) { Console.WriteLine("User not found."); return; }
            if (u.UserId == current.UserId) { Console.WriteLine("You cannot delete your own account."); return; }
            DataStore.Users.Remove(u);
            Console.WriteLine("Account '" + u.Username + "' deleted.");
        }

        public static void ManageAccounts(User current)
        {
            while (true)
            {
                UI.Header("Manage Accounts");
                Console.WriteLine("  1. View all accounts");
                Console.WriteLine("  2. Create account");
                Console.WriteLine("  3. Delete account");
                Console.WriteLine("  0. Back");
                int c = UI.ReadInt("Choice: ", 0, 3);
                switch (c)
                {
                    case 1: ViewAccounts(); UI.Pause(); break;
                    case 2: CreateAccount(); UI.Pause(); break;
                    case 3: DeleteAccount(current); UI.Pause(); break;
                    case 0: return;
                }
            }
        }
    }

    static class InventoryService
    {
        private static readonly string[] Headers = { "Product ID", "Name", "Category", "Price (PHP)", "Stock", "Branch" };
        private static readonly string[] CustHeaders = { "Product ID", "Name", "Category", "Price (PHP)", "Availability", "Branch" };

        private static string[] ToRow(Product p, bool customerView)
        {
            return new[]
            {
                p.ProductId, p.Name, p.Category, p.Price.ToString("N2"),
                customerView ? (p.Stock > 0 ? "In stock" : "Out of stock") : p.Stock.ToString(),
                DataStore.BranchName(p.BranchId)
            };
        }

        private static void Show(string title, List<Product> list, bool customerView)
        {
            UI.PrintTable(title, customerView ? CustHeaders : Headers,
                list.Select(p => ToRow(p, customerView)).ToList(),
                customerView ? new[] { 3 } : new[] { 3, 4 });
        }


        public static void ViewProducts(int branchId, string title, bool customerView = false)
        {
            var list = DataStore.Products
                .Where(p => branchId == 0 || p.BranchId == branchId)
                .OrderBy(p => p.BranchId).ThenBy(p => p.ProductId)
                .ToList();
            Show(title, list, customerView);
        }

        public static void SearchProducts(int branchId, bool customerView = false)
        {
            UI.Header("Search Products");
            string key = UI.ReadNonEmpty("Enter product ID, name or category: ");
            var results = DataStore.Products
                .Where(p => (branchId == 0 || p.BranchId == branchId) &&
                            (p.ProductId.Equals(key, StringComparison.OrdinalIgnoreCase) ||
                             p.Name.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 ||
                             p.Category.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0))
                .OrderBy(p => p.BranchId).ThenBy(p => p.ProductId)
                .ToList();
            Show("SEARCH RESULTS FOR \"" + key + "\"", results, customerView);
        }

        public static void AddProduct(int branchId)
        {
            UI.Header("Add Product - " + DataStore.BranchName(branchId));
            string id;
            while (true)
            {
                id = UI.ReadNonEmpty("Product ID: ").ToUpper();
                if (DataStore.Products.Any(p => p.BranchId == branchId && p.ProductId == id))
                    Console.WriteLine("That product ID already exists in this branch.");
                else break;
            }
            string name = UI.ReadNonEmpty("Product name: ");
            string category = UI.ReadNonEmpty("Category: ");
            decimal price = UI.ReadDecimal("Price (PHP): ");
            int stock = UI.ReadInt("Initial stock: ", 0);

            DataStore.Products.Add(new Product(id, name, category, price, stock, branchId));
            Console.WriteLine("Product '" + name + "' added to " + DataStore.BranchName(branchId) + ".");
        }

        public static void AdminAddProduct()
        {
            int branchId = DataStore.ChooseBranch("Assign product to branch ID: ");
            AddProduct(branchId);
        }

        public static void UpdateStock(int branchId)
        {
            ViewProducts(branchId, "UPDATE STOCK - " + (branchId == 0 ? "ALL BRANCHES" : DataStore.BranchName(branchId)));
            string id = UI.ReadNonEmpty("Enter product ID to update: ").ToUpper();
            var p = DataStore.Products.FirstOrDefault(x => x.ProductId == id && x.BranchId == branchId);
            if (p == null) { Console.WriteLine("Product not found in this branch."); return; }

            Console.WriteLine("Current stock of '" + p.Name + "': " + p.Stock);
            Console.WriteLine("  1) Add stock   2) Remove stock   3) Set exact quantity");
            int c = UI.ReadInt("Choice: ", 1, 3);
            switch (c)
            {
                case 1:
                    p.Stock += UI.ReadInt("Quantity to add: ", 1);
                    break;
                case 2:
                    int remove = UI.ReadInt("Quantity to remove: ", 1);
                    if (remove > p.Stock) { Console.WriteLine("Cannot remove more than the current stock."); return; }
                    p.Stock -= remove;
                    break;
                case 3:
                    p.Stock = UI.ReadInt("New stock quantity: ", 0);
                    break;
            }
            Console.WriteLine("Stock updated. New stock: " + p.Stock);
        }

        public static void AdminUpdateStock()
        {
            int branchId = DataStore.ChooseBranch("Branch ID: ");
            UpdateStock(branchId);
        }
    }

    static class PurchaseService
    {
        private static readonly string[] Headers =
            { "Purchase ID", "Customer", "Branch", "Product", "Qty", "Unit Price (PHP)", "Total (PHP)", "Date", "Payment" };

        private static string[] ToRow(Purchase p)
        {
            return new[]
            {
                p.PurchaseId.ToString(), p.CustomerName, DataStore.BranchName(p.BranchId),
                p.ProductName + " (" + p.ProductId + ")", p.Quantity.ToString(),
                p.UnitPrice.ToString("N2"), p.Total.ToString("N2"), p.DateCreated.ToString("yyyy-MM-dd"),
                p.PaymentMethod
            };
        }

        private static void Show(string title, List<Purchase> list)
        {
            UI.PrintTable(title, Headers, list.Select(ToRow).ToList(), 0, 4, 5, 6);
            Console.WriteLine("  Total sales amount: PHP " + list.Sum(p => p.Total).ToString("N2"));
        }


        public static void ViewPurchases(int branchId, string title)
        {
            var list = DataStore.Purchases.Where(p => branchId == 0 || p.BranchId == branchId)
                                          .OrderBy(p => p.PurchaseId).ToList();
            Show(title, list);
        }



        public static void SalesChart(int branchId, string title)
        {
            int lastYear = DateTime.Now.Year;
            int firstYear = lastYear - 2;
            var list = DataStore.Purchases
                .Where(p => (branchId == 0 || p.BranchId == branchId)
                            && p.DateCreated.Year >= firstYear && p.DateCreated.Year <= lastYear)
                .ToList();

            UI.Header(title);
            if (list.Count == 0)
            {
                UI.Say("  No purchase records in the last 3 years.", ConsoleColor.Red);
                return;
            }

            decimal[,] totals = new decimal[3, 4];
            foreach (var p in list)
                totals[p.DateCreated.Year - firstYear, (p.DateCreated.Month - 1) / 3] += p.Total;

            Color[] yearColors = { Color.Aqua, Color.Yellow, Color.Green };

            var quarterly = new BarChart()
                .Width(70)
                .Label("[bold]Total sales per quarter (PHP)[/]")
                .CenterLabel();
            for (int yi = 0; yi < 3; yi++)
            {
                for (int q = 0; q < 4; q++)
                {
                    bool future = (firstYear + yi == lastYear) && q > (DateTime.Now.Month - 1) / 3;
                    if (future) continue;
                    quarterly.AddItem((firstYear + yi) + " Q" + (q + 1), (double)totals[yi, q], yearColors[yi]);
                }
            }
            AnsiConsole.Write(quarterly);
            AnsiConsole.WriteLine();

            var yearly = new BarChart()
                .Width(70)
                .Label("[bold]Total sales per year (PHP)[/]")
                .CenterLabel();
            for (int yi = 0; yi < 3; yi++)
            {
                decimal sum = 0;
                for (int q = 0; q < 4; q++) sum += totals[yi, q];
                yearly.AddItem((firstYear + yi).ToString(), (double)sum, yearColors[yi]);
            }
            AnsiConsole.Write(yearly);

            AnsiConsole.WriteLine();
            UI.Say("  Based on " + list.Count + " purchase records (" + firstYear + " to " + lastYear + ").", ConsoleColor.Green);
        }

        public static void ViewMyPurchases(User customer)
        {
            var list = DataStore.Purchases
                .Where(p => p.CustomerUsername.Equals(customer.Username, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.PurchaseId).ToList();
            Show("MY PURCHASES", list);
        }

        public static void BuyProduct(User customer)
        {
            UI.Header("Buy Artwork");
            int branchId = DataStore.ChooseBranch("Choose branch ID to buy from: ");
            InventoryService.ViewProducts(branchId, "AVAILABLE ARTWORKS - " + DataStore.BranchName(branchId));

            string id = UI.ReadNonEmpty("Enter product ID to buy (0 to cancel): ").ToUpper();
            if (id == "0") return;

            var product = DataStore.Products.FirstOrDefault(x => x.ProductId == id && x.BranchId == branchId);
            if (product == null) { Console.WriteLine("Product not found in this branch."); return; }
            if (product.Stock <= 0) { Console.WriteLine("Sorry, '" + product.Name + "' is out of stock."); return; }

            int qty = UI.ReadInt("Quantity (1 to " + product.Stock + "): ", 1, product.Stock);
            decimal total = product.Price * qty;

            Console.WriteLine();
            Console.WriteLine("You are buying " + qty + " x " + product.Name + " for PHP " + total.ToString("N2") + ".");
            Console.Write("Confirm purchase? (y/n): ");
            if ((Console.ReadLine() ?? "").Trim().ToLower() != "y")
            {
                Console.WriteLine("Purchase cancelled.");
                return;
            }

            string payMethod, payRef;
            if (!PaymentService.Pay(total, out payMethod, out payRef))
            {
                Console.WriteLine("Payment was not completed. Purchase cancelled, no stock was taken.");
                return;
            }

            product.Stock -= qty;
            var purchase = new Purchase(DataStore.NextPurchaseId++, customer.Username, customer.FullName,
                                        branchId, product.ProductId, product.Name, qty, product.Price);
            purchase.PaymentMethod = payMethod;
            purchase.PaymentRef = payRef;
            DataStore.Purchases.Add(purchase);

            var rows = new List<string[]>
            {
                new[] { "Purchase ID", purchase.PurchaseId.ToString() },
                new[] { "Customer", purchase.CustomerName },
                new[] { "Branch", DataStore.BranchName(branchId) },
                new[] { "Product", product.Name + " (" + product.ProductId + ")" },
                new[] { "Quantity", qty.ToString() },
                new[] { "Unit price", "PHP " + purchase.UnitPrice.ToString("N2") },
                new[] { "Total", "PHP " + purchase.Total.ToString("N2") },
                new[] { "Date", purchase.DateCreated.ToString("yyyy-MM-dd HH:mm") },
                new[] { "Payment", purchase.PaymentMethod },
                new[] { "Payment reference", purchase.PaymentRef }
            };
            UI.PrintTable("PURCHASE RECEIPT", new[] { "Field", "Details" }, rows);
            Console.WriteLine("Thank you! Remaining stock of " + product.Name + ": " + product.Stock);
        }
    }

    static class OrderService
    {
        private static readonly string[] Headers =
            { "Order ID", "Customer", "Branch", "Description", "Size", "Est. Price (PHP)", "Status", "Date" };

        private static string[] ToRow(CustomOrder o)
        {
            return new[]
            {
                o.OrderId.ToString(), o.CustomerName, DataStore.BranchName(o.BranchId), o.Description,
                o.Size, o.EstimatedPrice.ToString("N2"), o.Status.ToString(), o.DateCreated.ToString("yyyy-MM-dd")
            };
        }

        public static void ViewOrders(int branchId, string title)
        {
            var list = DataStore.Orders.Where(o => branchId == 0 || o.BranchId == branchId)
                                       .OrderBy(o => o.OrderId).ToList();
            UI.PrintTable(title, Headers, list.Select(ToRow).ToList(), 0, 5);
        }

        public static void ViewMyOrders(User customer)
        {
            var list = DataStore.Orders
                .Where(o => o.CustomerUsername.Equals(customer.Username, StringComparison.OrdinalIgnoreCase))
                .OrderBy(o => o.OrderId).ToList();
            UI.PrintTable("MY CUSTOM ORDERS", Headers, list.Select(ToRow).ToList(), 0, 5);
        }

        public static void SubmitOrder(User customer)
        {
            UI.Header("Submit Custom Artwork Order");
            int branchId = DataStore.ChooseBranch("Choose branch ID to handle your order: ");

            string description = UI.ReadNonEmpty("Describe your artwork request: ");
            string size = UI.ReadNonEmpty("Preferred size (e.g., 24x36 in): ");
            decimal price = UI.ReadDecimal("Your budget / estimated price (PHP): ");

            var order = new CustomOrder(DataStore.NextOrderId++, customer.Username, customer.FullName,
                                        branchId, description, size, price);
            DataStore.Orders.Add(order);
            Console.WriteLine("Order #" + order.OrderId + " submitted to " + DataStore.BranchName(branchId) +
                              ". Status: " + order.Status);
        }

        public static void RegisterOrderForCustomer(int branchId)
        {
            UI.Header("Register Custom Order");
            string customerName = UI.ReadNonEmpty("Customer name: ");
            Console.Write("Customer username (Enter if walk-in): ");
            string username = (Console.ReadLine() ?? "").Trim();
            if (username.Length == 0) username = "walk-in";

            if (branchId == 0)
                branchId = DataStore.ChooseBranch("Assign to branch ID: ");

            string description = UI.ReadNonEmpty("Artwork description: ");
            string size = UI.ReadNonEmpty("Size: ");
            decimal price = UI.ReadDecimal("Estimated price (PHP): ");

            var order = new CustomOrder(DataStore.NextOrderId++, username, customerName, branchId,
                                        description, size, price);
            DataStore.Orders.Add(order);
            Console.WriteLine("Order #" + order.OrderId + " registered for " + DataStore.BranchName(branchId) + ".");
        }

        public static void UpdateStatus(int branchId)
        {
            ViewOrders(branchId, "UPDATE ORDER STATUS");
            int id = UI.ReadInt("Enter order ID (0 to cancel): ", 0);
            if (id == 0) return;
            var o = DataStore.Orders.FirstOrDefault(x => x.OrderId == id && (branchId == 0 || x.BranchId == branchId));
            if (o == null) { Console.WriteLine("Order not found."); return; }

            Console.WriteLine("Current status: " + o.Status);
            Console.WriteLine("  1) Pending   2) In Progress   3) Completed   4) Cancelled");
            int c = UI.ReadInt("New status: ", 1, 4);
            o.Status = (OrderStatus)(c - 1);
            Console.WriteLine("Order #" + o.OrderId + " is now " + o.Status + ".");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            UI.InitColors();

            if (DataStore.LoadAll())
            {
                UI.Say("Saved data loaded from: " + DataStore.DataFolder, ConsoleColor.Green);
            }
            else
            {
                DataStore.SeedData();
                DataStore.SaveAll();
                UI.Say("No saved data found. Sample data created and saved to: " + DataStore.DataFolder, ConsoleColor.Green);
            }

            DataStore.EnsureSalesHistory();
            DataStore.SaveAll();

            while (true)
            {
                UI.Header("Centralized Home Decor Inventory and Custom Order Management System");
                Console.WriteLine("  1. Login");
                Console.WriteLine("  2. Register as Customer");
                Console.WriteLine("  0. Exit");
                int choice = UI.ReadInt("Choice: ", 0, 2);

                if (choice == 0)
                {
                    UI.Say("Thank you for using the system. Goodbye!", ConsoleColor.Cyan);
                    Console.ResetColor();
                    break;
                }

                if (choice == 2)
                {
                    AccountService.RegisterCustomer();
                    UI.Pause();
                    continue;
                }

                User user = null;
                for (int attempt = 1; attempt <= 3 && user == null; attempt++)
                {
                    user = AccountService.Login();
                    if (user == null)
                        Console.WriteLine("Invalid username or password. Attempt " + attempt + " of 3.");
                }

                if (user == null)
                {
                    Console.WriteLine("Too many failed attempts.");
                    UI.Pause();
                    continue;
                }

                Console.WriteLine("\nWelcome, " + user.FullName + "! Logged in as " + user.Role + ".");
                user.ShowMenu();
                Console.WriteLine("You have been logged out.");
            }
        }
    }
}
