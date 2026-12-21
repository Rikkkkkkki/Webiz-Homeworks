
// ============================================================
//  Parking Fee Calculator – დავალება (04 – Conditions)
// ============================================================
//  კოდი დაწერეთ პირდაპირ ამ ფაილში, ქვემოთ მონიშნულ ადგილებში.
//  ახალი პროექტის (.csproj) შექმნა საჭირო არ არის.
//
//  გაშვება (.NET 10 SDK):
//    1. ეს ფაილი ჩადეთ ცალკე, ცარიელ საქაღალდეში
//       (იქ .csproj ფაილი არ უნდა იყოს).
//    2. გახსენით ტერმინალი ამ საქაღალდეში.
//    3. შეამოწმეთ ვერსია:   dotnet --version   (უნდა იყოს 10.x)
//    4. გაუშვით:            dotnet run ParkingFeeCalculator.cs
// ============================================================

// ₾ სიმბოლო კონსოლში სწორად რომ გამოჩნდეს
Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. const მნიშვნელობები (უფასო წუთები, ფასდაკლებები, ლიმიტები, ღამის საფასური...)

const decimal carPricePerHour = 2.00m;
const decimal motorcyclePricePerHour = 1.00m;
const decimal busPricePerHour = 5.00m;
const decimal truckPricePerHour = 7.00m;

const int freeMinutes = 15;
const decimal weekendDiscount = 50m;
const decimal regularDiscount = 10m;
const decimal electricDiscount = 15m;
const decimal maxDiscount = 70m;
const decimal maxDailyFee = 20.00m;
const decimal nightServiceFee = 3.00m;
const int nightServiceMinutes = 720;


// 2. მონაცემების შეყვანა და შემოწმება int.TryParse()-ით

Console.Write("Vehicle Type \n" +
              "1 - Car \n" +
              "2 - Motorcycle \n" +
              "3 - Bus \n" +
              "4 - Truck:");

if (!int.TryParse(Console.ReadLine(), out int transportNum))
{
    Console.WriteLine("input must be an integer.");
}

if (transportNum < 1 || transportNum > 4)
{
    Console.WriteLine("Vehicle type must be between 1 and 4.");
}


Console.Write("Weekday number(1-7): ");

if (!int.TryParse(Console.ReadLine(), out int weekdayNum))
{
    Console.WriteLine("All inputs must be integers.");
}

if (weekdayNum < 1 || weekdayNum > 7)
{
    Console.WriteLine("Weekday must be between 1 and 7.");
}


Console.Write("Parking Duration (minutes): ");

if (!int.TryParse(Console.ReadLine(), out int parkingTime))
{
    Console.WriteLine("All inputs must be integers.");
}

if (parkingTime < 1 || parkingTime > 1440)
{
    Console.WriteLine("Parking duration must be between 1 and 1440 minutes.");
}


Console.Write("Regular Customer (1-Yes, 0-No): ");

if (!int.TryParse(Console.ReadLine(), out int regularInput))
{
    Console.WriteLine("All inputs must be integers.");
}

if (regularInput != 0 && regularInput != 1)
{
    Console.WriteLine("Regular customer value must be 1 or 0.");
}


Console.Write("Electric Vehicle (1-Yes, 0-No): ");

if (!int.TryParse(Console.ReadLine(), out int electricInput))
{
    Console.WriteLine("All inputs must be integers.");
}

if (electricInput != 0 && electricInput != 1)
{
    Console.WriteLine("Electric vehicle value must be 1 or 0.");
}

bool isRegularCustomer = regularInput == 1;
bool isTransportElectric = electricInput == 1;


// 3. ტრანსპორტის სახელი და საათობრივი ტარიფი - switch expression

string transportName = transportNum switch
{
    1 => "Car",
    2 => "Motorcycle",
    3 => "Bus",
    4 => "Truck",
    _ => string.Empty
};

decimal pricePerHour = transportNum switch
{
    1 => carPricePerHour,
    2 => motorcyclePricePerHour,
    3 => busPricePerHour,
    4 => truckPricePerHour,
    _ => 0m
};


// 4. დაწყებული საათების დათვლა - %

int chargedHours = 0;

if (parkingTime > freeMinutes)
{
    chargedHours = parkingTime / 60;

    if (parkingTime % 60 > 0)
    {
        chargedHours++;
    }
}


// 5. ფასდაკლებები და დამატებითი პირობები — if / else, &&, ||, is

// საწყისი ფასის გამოთვლა
decimal basePrice = chargedHours * pricePerHour;

// ღამის მომსახურების საფასური
decimal nightFee = 0m;

if (parkingTime > nightServiceMinutes)
{
    nightFee = nightServiceFee;
}

// ღამის საფასურის დამატება ფასდაკლებამდე
decimal totalBeforeDiscount = basePrice + nightFee;


// ფასდაკლებების გამოთვლა
decimal totalDiscount = 0m;

// შაბათ-კვირის ფასდაკლება
if (weekdayNum == 6 || weekdayNum == 7)
{
    totalDiscount += weekendDiscount;
}

// მუდმივი მომხმარებლის ფასდაკლება
if (isRegularCustomer)
{
    totalDiscount += regularDiscount;
}

// ელექტროტრანსპორტის ფასდაკლება
if (isTransportElectric && transportName is not ("Bus" or "Truck"))
{
    totalDiscount += electricDiscount;
}

// ფასდაკლების მაქსიმალური ზღვარი - 70%
if (totalDiscount > maxDiscount)
{
    totalDiscount = maxDiscount;
}


// საბოლოო ფასის გამოთვლა
decimal finalPrice = totalBeforeDiscount * (1 - totalDiscount / 100m);

// მაქსიმალური გადასახადი - 20 ლარი
if (finalPrice > maxDailyFee)
{
    finalPrice = maxDailyFee;
}


// 6. შედეგის დაბეჭდვა - String Interpolation

string dayType = weekdayNum == 6 || weekdayNum == 7
    ? "Weekend"
    : "Weekday";

Console.WriteLine();

Console.WriteLine($"Vehicle: {transportName}");
Console.WriteLine($"Day Type: {dayType}");
Console.WriteLine($"Charged Hours: {chargedHours}");

Console.WriteLine();

Console.WriteLine($"Base Price: {basePrice:F2} ₾");
Console.WriteLine($"Night Service Fee: {nightFee:F2} ₾");
Console.WriteLine($"Total Discount: {totalDiscount:F0}%");

Console.WriteLine();

Console.WriteLine($"Final Price: {finalPrice:F2} ₾");
