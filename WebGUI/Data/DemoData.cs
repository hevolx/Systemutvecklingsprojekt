using Datalayer;
using Entities.Model;

namespace WebGUI.Data
{
    /// <summary>
    /// Fyller en nyskapad webbdatabas med några kunder och fem veckors avslutade bokningar
    /// och betalda beställningar för RestoNation N1, så att statistik, kundregister och
    /// bokföring har något att visa. Dagens bokningar läggs till för servitörsvyn.
    /// Datumen räknas från dagens datum, så att filtren Idag/Vecka/Månad alltid har data.
    /// </summary>
    public static class DemoData
    {
        private const int RestaurantId = 1;
        private static readonly int[] Waiters = { 4, 5 };

        public static void Seed(RestoNationContext context)
        {
            var random = new Random(2508);
            var today = DateOnly.FromDateTime(DateTime.Today);

            var customers = new List<Customer>
            {
                NewCustomer("Anna", "Berg", "0701112233", "anna.berg@example.com", 82),
                NewCustomer("Johan", "Ek", "0702223344", "johan.ek@example.com", 55),
                NewCustomer("Sara", "Lund", "0703334455", "sara.lund@example.com", 23),
                NewCustomer("Erik", "Holm", "0704445566", "erik.holm@example.com", 47),
                NewCustomer("Lina", "Sjöberg", "0705556677", "lina.sjoberg@example.com", 12),
                NewCustomer("Mats", "Dahl", "0706667788", null, -1, member: false),
                NewCustomer("Karin", "Ström", "0707778899", "karin.strom@example.com", 91),
                NewCustomer("Ali", "Hassan", "0708889900", "ali.hassan@example.com", 36),
            };
            context.Customers.AddRange(customers);
            context.SaveChanges();

            var customerIds = customers.Select(c => c.CustomerId).Append(1).ToArray();
            var tables = context.Tables.Where(t => t.RestaurantId == RestaurantId).ToList();
            var menu = context.MenuItems.ToList();
            var food = menu.Where(m => m.Category is MenuItem.MenuItemCategory.Middag or MenuItem.MenuItemCategory.Lunch).ToList();
            var drinks = menu.Where(m => m.Category is MenuItem.MenuItemCategory.Dryck or MenuItem.MenuItemCategory.Alkoholdryck).ToList();

            TimeOnly[] lunchSlots = { new(11, 0), new(11, 30), new(12, 0), new(12, 30), new(13, 0) };
            TimeOnly[] dinnerSlots = { new(17, 0), new(17, 30), new(18, 0), new(18, 30), new(19, 0), new(19, 30), new(20, 0) };

            // Avslutade bokningar de senaste 35 dagarna (inklusive tidigare i dag)
            for (int daysAgo = 35; daysAgo >= 0; daysAgo--)
            {
                var date = today.AddDays(-daysAgo);
                int count = random.Next(4, 9);
                for (int i = 0; i < count; i++)
                {
                    bool lunch = random.Next(3) == 0;
                    var slot = lunch ? lunchSlots[random.Next(lunchSlots.Length)] : dinnerSlots[random.Next(dinnerSlots.Length)];
                    var start = date.ToDateTime(slot);
                    if (daysAgo == 0 && start.AddHours(2) > DateTime.Now) continue; // Bara redan avslutade sittningar i dag

                    var table = tables[random.Next(tables.Count)];
                    int guests = Math.Max(1, Math.Min(table.NumberOfSeats, random.Next(1, 7)));
                    int waiter = Waiters[random.Next(Waiters.Length)];

                    var booking = new Booking
                    {
                        CustomerId = customerIds[random.Next(customerIds.Length)],
                        RestaurantId = RestaurantId,
                        EmployeeId = waiter,
                        TableId = table.TableId,
                        Date = date,
                        TimeSlot = slot,
                        NumberOfGuests = guests,
                        Type = lunch ? Booking.BookingType.Lunch : Booking.BookingType.Dinner,
                        Status = Booking.BookingStatus.Avslutad
                    };

                    var order = new Order
                    {
                        EmployeeId = waiter,
                        TableId = table.TableId,
                        Booking = booking,
                        CreatedAt = start.AddMinutes(random.Next(5, 25)),
                        ClosedAt = start.AddMinutes(random.Next(70, 115)),
                        IsPaid = true,
                        TipAmount = random.Next(4) == 0 ? 0 : random.Next(2, 13) * 10
                    };

                    var dishes = lunch
                        ? food.Where(f => f.Category == MenuItem.MenuItemCategory.Lunch).ToList()
                        : food.Where(f => f.Category == MenuItem.MenuItemCategory.Middag).ToList();
                    for (int g = 0; g < guests; g++)
                    {
                        AddItem(order, dishes[random.Next(dishes.Count)]);
                        AddItem(order, drinks[random.Next(drinks.Count)]);
                    }

                    context.Bookings.Add(booking);
                    context.Orders.Add(order);
                }
            }

            // Några takeaway-beställningar
            for (int daysAgo = 20; daysAgo >= 1; daysAgo -= 3)
            {
                var date = today.AddDays(-daysAgo);
                var slot = new TimeOnly(random.Next(16, 20), 15);
                var booking = new Booking
                {
                    CustomerId = 1,
                    RestaurantId = RestaurantId,
                    EmployeeId = Waiters[random.Next(Waiters.Length)],
                    Date = date,
                    TimeSlot = slot,
                    NumberOfGuests = 1,
                    Type = Booking.BookingType.Takeaway,
                    Delivery = (Booking.DeliveryService)random.Next(4),
                    Status = Booking.BookingStatus.Avslutad
                };
                var order = new Order
                {
                    EmployeeId = booking.EmployeeId,
                    Booking = booking,
                    CreatedAt = date.ToDateTime(slot),
                    ClosedAt = date.ToDateTime(slot).AddMinutes(20),
                    IsPaid = true
                };
                AddItem(order, food[random.Next(food.Count)]);
                AddItem(order, drinks[random.Next(drinks.Count)]);
                context.Bookings.Add(booking);
                context.Orders.Add(order);
            }

            // Kommande bokningar i dag, så att bordskartan och bokningslistan inte är tomma
            var usedTables = new HashSet<int>();
            foreach (var hour in new[] { 2, 3, 4 })
            {
                var start = DateTime.Now.AddHours(hour);
                if (start.Date != DateTime.Today || start.Hour >= 23) continue;
                var slot = new TimeOnly(start.Hour, start.Minute >= 30 ? 30 : 0);
                var table = tables.Where(t => !usedTables.Contains(t.TableId)).OrderBy(_ => random.Next()).First();
                usedTables.Add(table.TableId);
                context.Bookings.Add(new Booking
                {
                    CustomerId = customers[random.Next(customers.Count)].CustomerId,
                    RestaurantId = RestaurantId,
                    EmployeeId = Waiters[random.Next(Waiters.Length)],
                    TableId = table.TableId,
                    Date = today,
                    TimeSlot = slot,
                    NumberOfGuests = Math.Min(table.NumberOfSeats, 2),
                    Type = slot.Hour < 15 ? Booking.BookingType.Lunch : Booking.BookingType.Dinner,
                    Status = Booking.BookingStatus.Bokat
                });
            }

            // Pågående sittningar just nu (ett bord med gäster, ett som har betalat),
            // så att bordskartan visar alla statusfärger under restaurangens öppettider
            var now = DateTime.Now;
            if (now.Hour >= 10 && now.Hour < 23)
            {
                var currentSlot = new TimeOnly(now.Hour, now.Minute >= 30 ? 30 : 0);
                foreach (var paid in new[] { false, true })
                {
                    var table = tables.Where(t => !usedTables.Contains(t.TableId)).OrderBy(_ => random.Next()).First();
                    usedTables.Add(table.TableId);
                    var booking = new Booking
                    {
                        CustomerId = customers[random.Next(customers.Count)].CustomerId,
                        RestaurantId = RestaurantId,
                        EmployeeId = Waiters[random.Next(Waiters.Length)],
                        TableId = table.TableId,
                        Date = today,
                        TimeSlot = currentSlot,
                        NumberOfGuests = Math.Min(table.NumberOfSeats, 2),
                        Type = currentSlot.Hour < 15 ? Booking.BookingType.Lunch : Booking.BookingType.Dinner,
                        Status = paid ? Booking.BookingStatus.Betald : Booking.BookingStatus.Aktivt
                    };
                    var order = new Order
                    {
                        Booking = booking,
                        TableId = table.TableId,
                        EmployeeId = booking.EmployeeId,
                        CreatedAt = today.ToDateTime(currentSlot).AddMinutes(10),
                        ClosedAt = paid ? now : null,
                        IsPaid = paid
                    };
                    AddItem(order, food[random.Next(food.Count)]);
                    AddItem(order, food[random.Next(food.Count)]);
                    AddItem(order, drinks[random.Next(drinks.Count)]);
                    context.Bookings.Add(booking);
                    context.Orders.Add(order);
                }
            }

            context.SaveChanges();
        }

        private static void AddItem(Order order, MenuItem item)
        {
            var existing = order.OrderItems.FirstOrDefault(oi => oi.MenuItemId == item.MenuItemId);
            if (existing != null)
            {
                existing.Quantity++;
                return;
            }
            order.OrderItems.Add(new OrderItem { MenuItemId = item.MenuItemId, MenuItem = item, Quantity = 1 });
        }

        private static Customer NewCustomer(string first, string last, string phone, string? email, int points, bool member = true)
        {
            var customer = new Customer
            {
                FirstName = first,
                LastName = last,
                PhoneNumber = phone,
                Email = email,
                RestaurantId = RestaurantId,
                IsLoyaltyMember = member,
                LoyaltyPoints = points
            };
            customer.LoyaltyLevel = customer.CalculateLoyaltyLevel();
            return customer;
        }
    }
}
