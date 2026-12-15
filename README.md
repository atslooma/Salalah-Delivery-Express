# Salalah Delivery Express

A C# console application modelling a local delivery service in Salalah: customers, drivers and deliveries with status tracking.

> 🚧 **Work in progress.** The models are in place; the main program is still being built.

---

## Planned Features

- Customer records (name, address, city).
- Drivers with phone and vehicle number, each with a list of assigned deliveries.
- Deliveries linking a customer to a driver.
- Delivery status tracking (starts as `Pending`, then updated).

## Tech Stack

- C# (.NET 8)
- Object-Oriented Programming

## Project Structure

```
Customer.cs   # Customer details
Driver.cs     # Driver details + assigned deliveries
Delivery.cs   # Delivery, customer–driver link, status
Program.cs    # Entry point
```

## Getting Started

**Requirements:** .NET 8 SDK

```bash
git clone https://github.com/atslooma/Salalah-Delivery-Express.git
cd Salalah-Delivery-Express
dotnet run
```

---

<div dir="rtl">

## نبذة بالعربي

تطبيق Console بلغة C# يحاكي خدمة توصيل محلية في صلالة: العملاء، والسائقين، وطلبات التوصيل مع متابعة حالة كل طلب.
🚧 المشروع قيد التطوير.

</div>
