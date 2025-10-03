using System;
using System.Collections.Generic;

namespace DesignPrinciplesDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SRP Demo ===");
            SRP.Demo.Run();
            Console.WriteLine();

            Console.WriteLine("=== OCP Demo ===");
            OCP.Demo.Run();
            Console.WriteLine();

            Console.WriteLine("=== ISP Demo ===");
            ISP.Demo.Run();
            Console.WriteLine();

            Console.WriteLine("=== DIP Demo ===");
            DIP.Demo.Run();
            Console.WriteLine();
        }
    }
}

namespace SRP
{
    public class Order
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
    }

    public interface IPriceCalculator
    {
        double CalculateTotalPrice(Order order);
    }

    public class PriceCalculator : IPriceCalculator
    {
        public double CalculateTotalPrice(Order order)
            => order.Quantity * order.Price * 0.9;
    }

    public interface IPaymentProcessor
    {
        void ProcessPayment(Order order, string paymentDetails);
    }

    public class PaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(Order order, string paymentDetails)
        {
            var amount = order.Quantity * order.Price * 0.9;
            Console.WriteLine($"Payment of {amount:C} processed for {order.ProductName} using {paymentDetails}");
        }
    }

    public interface INotifier
    {
        void SendConfirmation(string email, Order order);
    }

    public class EmailNotifier : INotifier
    {
        public void SendConfirmation(string email, Order order)
            => Console.WriteLine($"Confirmation email sent to: {email} for order of {order.ProductName}");
    }

    public static class Demo
    {
        public static void Run()
        {
            var order = new Order { ProductName = "Phone", Quantity = 2, Price = 299.99 };
            IPriceCalculator calc = new PriceCalculator();
            IPaymentProcessor payment = new PaymentProcessor();
            INotifier notifier = new EmailNotifier();

            var total = calc.CalculateTotalPrice(order);
            Console.WriteLine($"Total: {total:C}");
            payment.ProcessPayment(order, "VISA **** 1234");
            notifier.SendConfirmation("student@example.com", order);
        }
    }
}

namespace OCP
{
    public class Employee
    {
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public ISalaryPolicy SalaryPolicy { get; set; }
    }

    public interface ISalaryPolicy
    {
        double CalculateSalary(Employee employee);
    }

    public class PermanentSalaryPolicy : ISalaryPolicy
    {
        public double CalculateSalary(Employee e) => e.BaseSalary * 1.2;
    }

    public class ContractSalaryPolicy : ISalaryPolicy
    {
        public double CalculateSalary(Employee e) => e.BaseSalary * 1.1;
    }

    public class InternSalaryPolicy : ISalaryPolicy
    {
        public double CalculateSalary(Employee e) => e.BaseSalary * 0.8;
    }

    public static class Demo
    {
        public static void Run()
        {
            var permanent = new Employee { Name = "Alice", BaseSalary = 1000, SalaryPolicy = new PermanentSalaryPolicy() };
            var contract = new Employee { Name = "Bob", BaseSalary = 1000, SalaryPolicy = new ContractSalaryPolicy() };
            var intern = new Employee { Name = "Charlie", BaseSalary = 1000, SalaryPolicy = new InternSalaryPolicy() };

            Console.WriteLine($"{permanent.Name}: {permanent.SalaryPolicy.CalculateSalary(permanent):C}");
            Console.WriteLine($"{contract.Name}: {contract.SalaryPolicy.CalculateSalary(contract):C}");
            Console.WriteLine($"{intern.Name}: {intern.SalaryPolicy.CalculateSalary(intern):C}");
        }
    }
}

namespace ISP
{
    public interface IPrinter
    {
        void Print(string content);
    }

    public interface IScanner
    {
        void Scan(string content);
    }

    public interface IFax
    {
        void Fax(string content);
    }

    public class AllInOnePrinter : IPrinter, IScanner, IFax
    {
        public void Print(string content) => Console.WriteLine("Printing: " + content);
        public void Scan(string content) => Console.WriteLine("Scanning: " + content);
        public void Fax(string content) => Console.WriteLine("Faxing: " + content);
    }

    public class BasicPrinter : IPrinter
    {
        public void Print(string content) => Console.WriteLine("Printing: " + content);
    }

    public static class Demo
    {
        public static void Run()
        {
            var all = new AllInOnePrinter();
            var basic = new BasicPrinter();

            all.Print("Doc1");
            all.Scan("Doc1");
            all.Fax("Doc1");

            basic.Print("Doc2");
        }
    }
}

namespace DIP
{
    public interface IMessageSender
    {
        void Send(string message);
    }

    public class EmailSender : IMessageSender
    {
        public void Send(string message) => Console.WriteLine("Email sent: " + message);
    }

    public class SmsSender : IMessageSender
    {
        public void Send(string message) => Console.WriteLine("SMS sent: " + message);
    }

    public class NotificationService
    {
        private readonly IEnumerable<IMessageSender> _senders;

        public NotificationService(IEnumerable<IMessageSender> senders)
        {
            _senders = senders;
        }

        public void SendNotification(string message)
        {
            foreach (var s in _senders)
                s.Send(message);
        }
    }

    public static class Demo
    {
        public static void Run()
        {
            var senders = new List<IMessageSender> { new EmailSender(), new SmsSender() };
            var service = new NotificationService(senders);
            service.SendNotification("Hello students!");
        }
    }
}

