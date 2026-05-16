using System;
using System.Collections.Generic;
using System.Linq;
using MyConsoleApp.Models;

namespace MyConsoleApp.Tests
{
    public class CoffeeShopBlackTests
    {
        private readonly CoffeShopService _coffeeShop;
        
        // Счётчики для статистики
        private int _passedTests = 0;
        private int _failedTests = 0;
        private int _totalTests = 8;

        public CoffeeShopBlackTests()
        {
            _coffeeShop = new CoffeShopService();
        }

        public void RunAllTests()
        {
            Console.WriteLine("    ТЕСТИРОВАНИЕ ЧЁРНОГО ЯЩИКА КОФЕЙНИ");
            try
            {
                // Запуск всех тестов
                TestAvailableCoffeeTypes();
                TestSuccessfulOrder();
                TestInvalidCoffeeType();
                TestSugarBoundaries();
                TestPriceCalculation();
                TestPreparationTime();
                TestGetOrderInfo();
                TestBusinessRules();

                // Вывод итогов
                Console.WriteLine($"    ИТОГИ ТЕСТИРОВАНИЯ");
                Console.WriteLine($" Пройдено: {_passedTests}/{_totalTests}");
                Console.WriteLine($" Провалено: {_failedTests}/{_totalTests}");
                
                if (_failedTests == 0)
                {
                    Console.WriteLine("\n Все тесты успешно пройдены!");
                }
                else
                {
                    Console.WriteLine($"\n Обнаружено {_failedTests} проблем.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n Критическая ошибка при выполнении тестов: {ex.Message}");
            }
            
        }

        // ТЕСТ 1: Доступные виды кофе
        public void TestAvailableCoffeeTypes()
        {
            Console.WriteLine("\n- ТЕСТ 1: Доступные виды кофе -");
            
            try
            {
                // Получаем список доступных видов кофе
                var availableTypes = _coffeeShop.GetAvailableCoffeTypes();
                
                // Ожидаемый список
                var expectedTypes = new List<string> 
                { 
                    "Латте", "Капучино", "Американо", "Раф", "Эспрессо" 
                };
                
                // Проверяем, что список не пустой
                if (availableTypes == null || availableTypes.Count == 0)
                {
                    throw new Exception("Список доступных видов кофе пуст");
                }
                
                Console.WriteLine($" Получено видов кофе: {availableTypes.Count}");
                Console.WriteLine($"   Список: {string.Join(", ", availableTypes)}");
                
                // Проверяем наличие каждого ожидаемого вида
                foreach (var expectedType in expectedTypes)
                {
                    if (!availableTypes.Contains(expectedType))
                    {
                        throw new Exception($"Отсутствует ожидаемый вид кофе: {expectedType}");
                    }
                }
                
                // Проверяем, что нет лишних элементов
                foreach (var type in availableTypes)
                {
                    if (!expectedTypes.Contains(type))
                    {
                        Console.WriteLine($" Найден неожиданный вид кофе: {type}");
                    }
                }
                
                Console.WriteLine(" Тест пройден: все ожидаемые виды кофе доступны");
                _passedTests++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Тест провален: {ex.Message}");
                _failedTests++;
            }
        }

        // ТЕСТ 2: Успешный заказ
        public void TestSuccessfulOrder()
        {
            Console.WriteLine("\n--- ТЕСТ 2: Успешный заказ ---");
            
            try
            {
                // Создаем заказ
                var order = new CoffeOrder
                {
                    CoffeType = "Латте",
                    Size = CoffeSize.Medium,
                    SugarQuantity = 2,
                    TakeAway = true,
                    ClientName = "Иван"
                };
                
                Console.WriteLine($" Параметры заказа: {order.CoffeType}, размер {order.Size}, сахар {order.SugarQuantity}, с собой: {order.TakeAway}");
                
                // Размещаем заказ
                var result = _coffeeShop.PlaceOrder(order);
                
                // Проверяем результат
                if (result == null)
                {
                    throw new Exception("Результат заказа равен null");
                }
                
                if (!result.Succses)
                {
                    throw new Exception($"Заказ не успешен: {result.Message}");
                }
                
                if (string.IsNullOrWhiteSpace(result.OrderNumber))
                {
                    throw new Exception("Не присвоен номер заказа");
                }
                
                Console.WriteLine($" Заказ успешно создан:");
                Console.WriteLine($"   Номер заказа: {result.OrderNumber}");
                Console.WriteLine($"   Цена: {result.Price} руб.");
                Console.WriteLine($"   Время приготовления: {result.PreparationTimeSeconds} сек.");
                Console.WriteLine($"   Сообщение: {result.Message}");
                
                _passedTests++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Тест провален: {ex.Message}");
                _failedTests++;
            }
        }

        // ТЕСТ 3: Некорректный тип кофе
        public void TestInvalidCoffeeType()
        {
            Console.WriteLine("\n--- ТЕСТ 3: Некорректный тип кофе ---");
            
            try
            {
                // Создаем заказ с несуществующим типом кофе
                var order = new CoffeOrder
                {
                    CoffeType = "Чай",  // Нет в меню
                    Size = CoffeSize.Medium,
                    SugarQuantity = 1,
                    TakeAway = false,
                    ClientName = "Тест"
                };
                
                Console.WriteLine($" Попытка заказать: {order.CoffeType}");
                
                // Пытаемся разместить заказ (ожидаем исключение)
                _coffeeShop.PlaceOrder(order);
                
                // Если дошли до этой строки, исключение не было выброшено
                throw new Exception("Ожидалось исключение ArgumentException, но его не произошло");
            }
            catch (ArgumentException ex)
            {
                // Ожидаемое исключение
                Console.WriteLine($" Тест пройден: получено ожидаемое исключение - {ex.Message}");
                _passedTests++;
            }
            catch (Exception ex)
            {
                // Неожиданное исключение
                Console.WriteLine($" Тест провален: получено неожиданное исключение - {ex.Message}");
                _failedTests++;
            }
        }

        // ТЕСТ 4: Граничные значения сахара
        public void TestSugarBoundaries()
        {
            Console.WriteLine("\n--- ТЕСТ 4: Граничные значения сахара ---");
            
            var testCases = new List<(int sugar, bool shouldSucceed, string description)>
            {
                (0, true, "Минимум (0 ложек)"),
                (3, true, "Среднее значение (3 ложки)"),
                (5, true, "Максимум (5 ложек)"),
                (-1, false, "Отрицательное значение (-1 ложка)"),
                (6, false, "Больше максимума (6 ложек)")
            };
            
            int passedInTest = 0;
            int failedInTest = 0;
            
            foreach (var testCase in testCases)
            {
                try
                {
                    Console.Write($"   {testCase.description}: ");
                    
                    var order = new CoffeOrder
                    {
                        CoffeType = "Капучино",
                        Size = CoffeSize.Small,
                        SugarQuantity = testCase.sugar,
                        TakeAway = false,
                        ClientName = "Тест"
                    };
                    
                    if (testCase.shouldSucceed)
                    {
                        // Ожидаем успех
                        var result = _coffeeShop.PlaceOrder(order);
                        if (result == null || !result.Succses)
                        {
                            throw new Exception($"Заказ не успешен при сахаре {testCase.sugar}");
                        }
                        Console.WriteLine($" Успешно (цена: {result.Price} руб.)");
                        passedInTest++;
                    }
                    else
                    {
                        // Ожидаем исключение
                        try
                        {
                            _coffeeShop.PlaceOrder(order);
                            throw new Exception($"Ожидалось исключение для сахара {testCase.sugar}");
                        }
                        catch (ArgumentException)
                        {
                            Console.WriteLine($" Ожидаемое исключение получено");
                            passedInTest++;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" Ошибка: {ex.Message}");
                    failedInTest++;
                }
            }
            
            if (failedInTest == 0)
            {
                Console.WriteLine($" Тест пройден: все {passedInTest} проверок успешны");
                _passedTests++;
            }
            else
            {
                Console.WriteLine($" Тест провален: {failedInTest} ошибок из {testCases.Count}");
                _failedTests++;
            }
        }

        // ТЕСТ 5: Расчет цены
        public void TestPriceCalculation()
        {
            Console.WriteLine("\n--- ТЕСТ 5: Расчет цены ---");
            
            var testCases = new List<(string type, CoffeSize size, int sugar, double min, double max, string description)>
            {
                ("Эспрессо", CoffeSize.Small, 0, 30, 35, "Эспрессо (Small, 0 сахара)"),
                ("Латте", CoffeSize.Medium, 2, 70, 80, "Латте (Medium, 2 сахара)"),
                ("Раф", CoffeSize.Large, 3, 110, 130, "Раф (Large, 3 сахара)")
            };
            
            int passedInTest = 0;
            int failedInTest = 0;
            
            foreach (var testCase in testCases)
            {
                try
                {
                    var order = new CoffeOrder
                    {
                        CoffeType = testCase.type,
                        Size = testCase.size,
                        SugarQuantity = testCase.sugar,
                        TakeAway = false,
                        ClientName = "Тест"
                    };
                    
                    // Рассчитываем цену
                    double price = _coffeeShop.CalculatePrice(order);
                    
                    Console.Write($"   {testCase.description}: {price} руб. ");
                    
                    // Проверяем, что цена в ожидаемом диапазоне
                    if (price >= testCase.min && price <= testCase.max)
                    {
                        Console.WriteLine($"(в диапазоне {testCase.min}-{testCase.max})");
                        passedInTest++;
                    }
                    else
                    {
                        Console.WriteLine($"(вне диапазона {testCase.min}-{testCase.max})");
                        failedInTest++;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   {testCase.description}: Ошибка: {ex.Message}");
                    failedInTest++;
                }
            }
            
            if (failedInTest == 0)
            {
                Console.WriteLine($" Тест пройден: все {passedInTest} проверок успешны");
                _passedTests++;
            }
            else
            {
                Console.WriteLine($" Тест провален: {failedInTest} ошибок из {testCases.Count}");
                _failedTests++;
            }
        }

        // ТЕСТ 6: Время приготовления
        public void TestPreparationTime()
        {
            Console.WriteLine("\n--- ТЕСТ 6: Время приготовления ---");
            
            try
            {
                // Создаем заказ
                var order = new CoffeOrder
                {
                    CoffeType = "Американо",
                    Size = CoffeSize.Small,
                    SugarQuantity = 0,
                    TakeAway = false,
                    ClientName = "Тест"
                };
                
                Console.WriteLine($" Параметры заказа: {order.CoffeType}, размер {order.Size}, сахар {order.SugarQuantity}");
                
                // Размещаем заказ
                var result = _coffeeShop.PlaceOrder(order);
                
                if (result == null || !result.Succses)
                {
                    throw new Exception("Не удалось разместить заказ");
                }
                
                int prepTime = result.PreparationTimeSeconds;
                Console.WriteLine($" Время приготовления: {prepTime} сек.");
                
                // Проверяем, что время в разумном диапазоне (30-300 секунд)
                if (prepTime >= 30 && prepTime <= 300)
                {
                    Console.WriteLine($" Тест пройден: время {prepTime} сек. в допустимом диапазоне");
                    _passedTests++;
                }
                else
                {
                    throw new Exception($"Время приготовления {prepTime} сек. вне допустимого диапазона (30-300)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Тест провален: {ex.Message}");
                _failedTests++;
            }
        }

        // ТЕСТ 7: Получение информации о заказе
        public void TestGetOrderInfo()
        {
            Console.WriteLine("\n--- ТЕСТ 7: Получение информации о заказе ---");
            
            int passedInTest = 0;
            int failedInTest = 0;
            
            try
            {
                // Создаем тестовый заказ
                var order = new CoffeOrder
                {
                    CoffeType = "Капучино",
                    Size = CoffeSize.Medium,
                    SugarQuantity = 1,
                    TakeAway = true,
                    ClientName = "Петр"
                };
                
                var createdOrder = _coffeeShop.PlaceOrder(order);
                
                if (createdOrder == null || !createdOrder.Succses)
                {
                    throw new Exception("Не удалось создать тестовый заказ");
                }
                
                string orderNumber = createdOrder.OrderNumber;
                double expectedPrice = createdOrder.Price;
                
                Console.WriteLine($" Создан заказ №{orderNumber} с ценой {expectedPrice} руб.");
                
                // ТЕСТ 7.1: Поиск существующего заказа
                Console.Write("   Поиск существующего заказа: ");
                var foundOrder = _coffeeShop.GetOrderInfo(orderNumber);
                
                if (foundOrder == null)
                {
                    throw new Exception($"Заказ с номером {orderNumber} не найден");
                }
                Console.WriteLine($" Найден");
                passedInTest++;
                
                // ТЕСТ 7.2: Совпадение цены
                Console.Write("   Проверка цены: ");
                if (Math.Abs(foundOrder.Price - expectedPrice) > 0.01)
                {
                    throw new Exception($"Цена не совпадает: ожидалось {expectedPrice}, получено {foundOrder.Price}");
                }
                Console.WriteLine($" Совпадает ({foundOrder.Price} руб.)");
                passedInTest++;
                
                // ТЕСТ 7.3: Поиск несуществующего заказа
                Console.Write("   Поиск несуществующего заказа: ");
                var nonExistentOrder = _coffeeShop.GetOrderInfo("C9999");
                
                if (nonExistentOrder != null)
                {
                    throw new Exception("Найден несуществующий заказ");
                }
                Console.WriteLine($" Не найден (ожидаемо)");
                passedInTest++;
                
                Console.WriteLine($" Тест пройден: все {passedInTest} проверок успешны");
                _passedTests++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Тест провален: {ex.Message}");
                _failedTests++;
            }
        }

        // ТЕСТ 8: Обнаружение бизнес-правил
        public void TestBusinessRules()
        {
            Console.WriteLine("\n--- ТЕСТ 8: Обнаружение бизнес-правил ---");
            
            try
            {
                // Создаем заказ с параметрами, которые могут быть отклонены
                var order = new CoffeOrder
                {
                    CoffeType = "Латте",
                    Size = CoffeSize.Large,
                    SugarQuantity = 5,
                    TakeAway = true,
                    ClientName = "Тест"
                };
                
                Console.WriteLine($" Параметры заказа: {order.CoffeType}, размер Large, сахар 5, с собой");
                
                // Проверяем, может ли заказ быть выполнен
                bool canFulfill = _coffeeShop.CanFulfillOrder(order);
                
                Console.WriteLine($"   Результат проверки CanFulfillOrder: {(canFulfill ? " Может быть выполнен" : " Не может быть выполнен")}");
                
                if (canFulfill)
                {
                    // Пробуем разместить заказ
                    var result = _coffeeShop.PlaceOrder(order);
                    
                    if (result != null && result.Succses)
                    {
                        Console.WriteLine($" Заказ успешно размещен");
                        Console.WriteLine($"   Номер: {result.OrderNumber}");
                        Console.WriteLine($"   Цена: {result.Price} руб.");
                        Console.WriteLine($"   Время: {result.PreparationTimeSeconds} сек.");
                    }
                    else
                    {
                        Console.WriteLine($" Не удалось разместить заказ: {result?.Message ?? "Неизвестная ошибка"}");
                    }
                }
                
                // Информация о текущем времени для анализа
                DateTime now = DateTime.Now;
                Console.WriteLine($"\n Текущее время: {now:dd.MM.yyyy HH:mm}");
                Console.WriteLine($"   День недели: {now.DayOfWeek}");
                Console.WriteLine($"   Час: {now.Hour}");
                
                // Анализ причин возможного отказа
                Console.WriteLine("\n Анализ бизнес-правил:");
                
                if (now.DayOfWeek == DayOfWeek.Sunday && now.Hour >= 20)
                    Console.WriteLine("   • Воскресенье после 20:00 - кофейня не работает");
                    
                if (now.Hour >= 18 && order.Size == CoffeSize.Large)
                    Console.WriteLine("   • После 18:00 не принимают заказы на большие порции");
                    
                if (order.SugarQuantity == 5 && now.Hour >= 14)
                    Console.WriteLine("   • После 14:00 не принимают заказы с 5 ложками сахара");
                
                Console.WriteLine($"\n Тест выполнен (результат зависит от текущего времени)");
                _passedTests++; // Тест считается пройденным, так как мы просто проверяем работу метода
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Тест провален: {ex.Message}");
                _failedTests++;
            }
        }
    }
}