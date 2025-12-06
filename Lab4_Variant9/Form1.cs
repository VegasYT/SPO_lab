using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Lab4_Variant9
{
    public partial class Form1 : Form
    {
        // Список записей о доступе
        List<AccessRecord> accessRecords = new List<AccessRecord>();

        public Form1()
        {
            InitializeComponent();
            dataGridViewRecords.AutoGenerateColumns = true;

            // Прячем надпись про результат условия до нажатия
            labelConditionResult.Visible = false;
        }

        private static readonly SHA256 sha256Instance = SHA256.Create();

        // Извлечение условия из кода
        private string ExtractCondition(string code)
        {
            try
            {
                int ifIndex = code.IndexOf("if");
                int openParen = code.IndexOf("(", ifIndex);
                int closeParen = code.IndexOf(")", openParen);
                
                if (openParen != -1 && closeParen != -1)
                {
                    return code.Substring(openParen + 1, closeParen - openParen - 1).Trim();
                }
            }
            catch { }
            
            return "условие не распознано";
        }

        // Вычисление условия на основе введённого кода
        private bool EvaluateCondition(string code, AccessRecord record)
        {
            string condition = ExtractCondition(code).ToLower();

            // Поддерживаемые условия для логина
            if (condition.Contains("login.length"))
            {
                if (condition.Contains(">="))
                {
                    int threshold = ExtractNumber(condition);
                    return record.Login.Length >= threshold;
                }
                else if (condition.Contains(">"))
                {
                    int threshold = ExtractNumber(condition);
                    return record.Login.Length > threshold;
                }
                else if (condition.Contains("<="))
                {
                    int threshold = ExtractNumber(condition);
                    return record.Login.Length <= threshold;
                }
                else if (condition.Contains("<"))
                {
                    int threshold = ExtractNumber(condition);
                    return record.Login.Length < threshold;
                }
                else if (condition.Contains("=="))
                {
                    int threshold = ExtractNumber(condition);
                    return record.Login.Length == threshold;
                }
            }

            // Поддерживаемые условия для email
            if (condition.Contains("email.contains"))
            {
                // Извлекаем что ищем (например, "@")
                int start = condition.IndexOf("\"");
                int end = condition.LastIndexOf("\"");
                if (start != -1 && end != -1 && end > start)
                {
                    string searchText = condition.Substring(start + 1, end - start - 1);
                    return record.Email.Contains(searchText);
                }
            }

            // Поддерживаемые условия для хэша пароля
            if (condition.Contains("passwordhash.length"))
            {
                if (condition.Contains("=="))
                {
                    int threshold = ExtractNumber(condition);
                    return record.PasswordHash.Length == threshold;
                }
            }

            // По умолчанию возвращаем false
            MessageBox.Show("Условие не распознано или не поддерживается.\n\n" +
                "Поддерживаемые условия:\n" +
                "- login.Length >= 5\n" +
                "- login.Length > 3\n" +
                "- email.Contains(\"@\")\n" +
                "- passwordHash.Length == 64",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            return false;
        }

        // Извлечение числа из условия
        private int ExtractNumber(string condition)
        {
            string digits = "";
            foreach (char c in condition)
            {
                if (char.IsDigit(c))
                {
                    digits += c;
                }
            }
            
            if (int.TryParse(digits, out int result))
            {
                return result;
            }
            
            return 0;
        }

        // Получение выделенной записи из таблицы
        private AccessRecord GetSelectedRecord()
        {
            // Проверяем, есть ли выделенная строка
            if (dataGridViewRecords.SelectedRows.Count > 0)
            {
                // Получаем индекс выделенной строки
                int selectedIndex = dataGridViewRecords.SelectedRows[0].Index;
                
                // Проверяем корректность индекса
                if (selectedIndex >= 0 && selectedIndex < accessRecords.Count)
                {
                    return accessRecords[selectedIndex];
                }
            }
            
            // Если ничего не выделено, пробуем получить через CurrentRow
            if (dataGridViewRecords.CurrentRow != null && 
                dataGridViewRecords.CurrentRow.Index >= 0 && 
                dataGridViewRecords.CurrentRow.Index < accessRecords.Count)
            {
                return accessRecords[dataGridViewRecords.CurrentRow.Index];
            }
            
            return null;
        }

        // ---------- БЛОК 1. Работа с бинарным файлом ----------
        
        private void buttonAddRecord_Click(object sender, EventArgs e)
        {
            // Открываем окно для ввода данных
            using (var inputForm = new InputRecordForm())
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    // Валидация email
                    if (!IsValidEmail(inputForm.Email))
                    {
                        MessageBox.Show("Некорректный формат email!", "Ошибка валидации", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    AccessRecord record = new AccessRecord
                    {
                        Login = inputForm.Login,
                        PasswordHash = HashPassword(inputForm.Password),
                        Email = inputForm.Email
                    };

                    accessRecords.Add(record);

                    // Обновляем таблицу
                    dataGridViewRecords.DataSource = null;
                    dataGridViewRecords.DataSource = accessRecords;
                }
            }
        }

        // Валидация email
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Проверка наличия @ и точки после @
            if (!email.Contains("@"))
                return false;

            int atIndex = email.IndexOf("@");
            
            // @ не должна быть первой или последней
            if (atIndex == 0 || atIndex == email.Length - 1)
                return false;

            // После @ должна быть точка
            string afterAt = email.Substring(atIndex + 1);
            if (!afterAt.Contains("."))
                return false;

            // Точка не должна быть сразу после @ или в конце
            if (afterAt.StartsWith(".") || afterAt.EndsWith("."))
                return false;

            return true;
        }

        // Хэширование пароля
        private string HashPassword(string password)
        {
            // Переиспользуем статический экземпляр SHA256
            lock (sha256Instance) // Потокобезопасность
            {
                byte[] bytes = sha256Instance.ComputeHash(Encoding.UTF8.GetBytes(password));
                
                // Оптимизация: используем StringBuilder с заранее известным размером
                StringBuilder builder = new StringBuilder(64); // SHA256 = 64 символа в hex
                
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                
                return builder.ToString();
            }
        }

        private void buttonSaveBinary_Click(object sender, EventArgs e)
        {
            try
            {
                // if-else для проверки наличия данных
                if (accessRecords.Count == 0)
                {
                    MessageBox.Show("Нет данных для сохранения.", "Предупреждение", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    // Есть данные - продолжаем
                }

                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, 
                    @"..\..\..\access_data.bin");
                path = Path.GetFullPath(path);

                // Буферизованная запись с увеличенным буфером
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write,
                                                    FileShare.None, 8192)) // Буфер 8192 байт
                using (BinaryWriter writer = new BinaryWriter(fs))
                {
                    writer.Write(accessRecords.Count);
                    
                    // if-else для демонстрации конструкции (вариант 9)
                    if (accessRecords.Count > 0)
                    {
                        foreach (var record in accessRecords)
                        {
                            writer.Write(record.Login);
                            writer.Write(record.PasswordHash);
                            writer.Write(record.Email);
                        }
                    }
                    else
                    {
                        // Ветка else (недостижима из-за проверки выше)
                    }
                    
                    // Принудительная запись буфера
                    writer.Flush();
                    fs.Flush(true); // true = записать на диск немедленно
                }
                
                MessageBox.Show($"Бинарный файл сохранён успешно в: {path}", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonLoadBinary_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, 
                    @"..\..\..\access_data.bin");
                path = Path.GetFullPath(path);

                // if-else для проверки существования файла
                if (!File.Exists(path))
                {
                    MessageBox.Show("Файл access_data.bin не найден!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    // Файл существует - продолжаем
                }

                // Временный список для загрузки
                List<AccessRecord> tempRecords = new List<AccessRecord>();

                // Буферизованное чтение с увеличенным буфером
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read,
                                                    FileShare.Read, 8192)) // Буфер 8192 байт
                using (BinaryReader reader = new BinaryReader(fs))
                {
                    int count = reader.ReadInt32();
                    
                    // if-else для проверки и предварительного выделения памяти
                    if (count > 0)
                    {
                        // Предварительное выделение памяти - оптимизация
                        tempRecords.Capacity = count;
                        
                        for (int i = 0; i < count; i++)
                        {
                            AccessRecord record = new AccessRecord
                            {
                                Login = reader.ReadString(),
                                PasswordHash = reader.ReadString(),
                                Email = reader.ReadString()
                            };
                            tempRecords.Add(record);
                        }
                    }
                    else
                    {
                        // Ветка else - файл пустой
                    }
                }

                // Очищаем и заполняем основной список
                accessRecords.Clear();
                accessRecords.AddRange(tempRecords); // AddRange быстрее чем foreach+Add

                // Обновляем DataGridView
                dataGridViewRecords.DataSource = null;
                dataGridViewRecords.DataSource = accessRecords;

                MessageBox.Show($"Данные загружены из файла: {path}\nЗагружено записей: {accessRecords.Count}",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки файла: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- БЛОК 2. Низкоуровневая функция ----------

        private void buttonMultiply_Click(object sender, EventArgs e)
        {
            try
            {
                int a = int.Parse(textBoxNum1.Text);
                int b = int.Parse(textBoxNum2.Text);

                int result = LowLevelMath.SafeMultiply(a, b);
                textBoxResult.Text = result.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректные целые числа!");
            }
            catch (OverflowException)
            {
                textBoxResult.Text = "OVERFLOW";
                MessageBox.Show("Ошибка: переполнение при умножении!", "Overflow", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ---------- БЛОК 3. Анализатор условий (if-else) ----------

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            listBoxOutput.Items.Clear();
            string code = richTextBoxCode.Text.Trim();

            // Проверка синтаксиса: наличие if
            if (!code.Contains("if"))
            {
                listBoxOutput.Items.Add("Ошибка: оператор if не найден");
                return;
            }

            // Проверка наличия фигурных скобок
            if (!code.Contains("{") || !code.Contains("}"))
            {
                listBoxOutput.Items.Add("Ошибка: отсутствуют фигурные скобки");
                return;
            }

            listBoxOutput.Items.Add("Ошибок не обнаружено");
            listBoxOutput.Items.Add("Код готов к выполнению");
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            listBoxOutput.Items.Clear();
            string code = richTextBoxCode.Text.Trim();

            // Проверяем наличие if
            if (!code.Contains("if"))
            {
                listBoxOutput.Items.Add("Ошибка выполнения: оператор if не найден");
                return;
            }

            // Проверяем наличие записей
            if (accessRecords.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну запись для анализа!", 
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем выделенную запись
            AccessRecord record = GetSelectedRecord();
            if (record == null)
            {
                MessageBox.Show("Выделите запись в таблице для анализа!", 
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listBoxOutput.Items.Add("=== Выполнение условного оператора ===");
            listBoxOutput.Items.Add($"Анализируемая запись:");
            listBoxOutput.Items.Add($"  Логин: {record.Login}");
            listBoxOutput.Items.Add($"  Email: {record.Email}");
            listBoxOutput.Items.Add("");

            // Парсим и выполняем условие
            bool conditionResult = EvaluateCondition(code, record);
            
            listBoxOutput.Items.Add($"Введённое условие: {ExtractCondition(code)}");
            listBoxOutput.Items.Add("");
            
            if (conditionResult)
            {
                listBoxOutput.Items.Add("Результат: TRUE");
                listBoxOutput.Items.Add("Выполнена ветка IF");
            }
            else
            {
                listBoxOutput.Items.Add("Результат: FALSE");
                listBoxOutput.Items.Add("Выполнена ветка ELSE");
            }
        }

        private void buttonCheckCondition_Click(object sender, EventArgs e)
        {
            listBoxOutput.Items.Clear();
            
            // Проверяем наличие записей
            if (accessRecords.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну запись для анализа!", 
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем выделенную запись
            AccessRecord record = GetSelectedRecord();
            if (record == null)
            {
                MessageBox.Show("Выделите запись в таблице для анализа!", 
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listBoxOutput.Items.Add("╔═══════════════════════════════════════╗");
            listBoxOutput.Items.Add("║  КОМПЛЕКСНЫЙ АНАЛИЗ ЗАПИСИ ДОСТУПА   ║");
            listBoxOutput.Items.Add("╚═══════════════════════════════════════╝");
            listBoxOutput.Items.Add("");
            
            listBoxOutput.Items.Add($"Анализируемая запись:");
            listBoxOutput.Items.Add($"  Логин: {record.Login}");
            listBoxOutput.Items.Add($"  Email: {record.Email}");
            listBoxOutput.Items.Add($"  Хэш пароля: {record.PasswordHash.Substring(0, 16)}...");
            listBoxOutput.Items.Add("");
            
            // Счётчики для статистики
            int totalChecks = 0;
            int passedChecks = 0;

            // ===== ПРОВЕРКА 1: Длина логина =====
            listBoxOutput.Items.Add("─────────────────────────────────────");
            listBoxOutput.Items.Add("Проверка 1: Длина логина");
            totalChecks++;
            
            int loginLength = record.Login.Length;
            int minLoginLength = 5;
            
            listBoxOutput.Items.Add($"  Условие: if (login.Length >= {minLoginLength})");
            
            if (loginLength >= minLoginLength)
            {
                listBoxOutput.Items.Add($"  ✓ TRUE: {loginLength} >= {minLoginLength}");
                listBoxOutput.Items.Add("  → Ветка IF: Логин валиден");
                passedChecks++;
            }
            else
            {
                listBoxOutput.Items.Add($"  ✗ FALSE: {loginLength} < {minLoginLength}");
                listBoxOutput.Items.Add("  → Ветка ELSE: Логин слишком короткий");
            }
            listBoxOutput.Items.Add("");

            // ===== ПРОВЕРКА 2: Наличие @ в email =====
            listBoxOutput.Items.Add("─────────────────────────────────────");
            listBoxOutput.Items.Add("Проверка 2: Валидность email");
            totalChecks++;
            
            listBoxOutput.Items.Add("  Условие: if (email.Contains(\"@\"))");
            
            if (record.Email.Contains("@"))
            {
                listBoxOutput.Items.Add("  ✓ TRUE: Email содержит '@'");
                listBoxOutput.Items.Add("  → Ветка IF: Email валиден");
                passedChecks++;
            }
            else
            {
                listBoxOutput.Items.Add("  ✗ FALSE: Email не содержит '@'");
                listBoxOutput.Items.Add("  → Ветка ELSE: Email невалиден");
            }
            listBoxOutput.Items.Add("");

            // ===== ПРОВЕРКА 3: Наличие точки после @ =====
            listBoxOutput.Items.Add("─────────────────────────────────────");
            listBoxOutput.Items.Add("Проверка 3: Формат email");
            totalChecks++;
            
            int atIndex = record.Email.IndexOf("@");
            bool hasDotAfterAt = false;
            
            if (atIndex != -1 && atIndex < record.Email.Length - 1)
            {
                string afterAt = record.Email.Substring(atIndex + 1);
                hasDotAfterAt = afterAt.Contains(".");
            }
            
            listBoxOutput.Items.Add("  Условие: if (email после '@' содержит '.')");
            
            if (hasDotAfterAt)
            {
                listBoxOutput.Items.Add("  ✓ TRUE: Формат корректен");
                listBoxOutput.Items.Add("  → Ветка IF: Email полностью валиден");
                passedChecks++;
            }
            else
            {
                listBoxOutput.Items.Add("  ✗ FALSE: Формат некорректен");
                listBoxOutput.Items.Add("  → Ветка ELSE: Email неполный");
            }
            listBoxOutput.Items.Add("");

            // ===== ПРОВЕРКА 4: Корректность хэша =====
            listBoxOutput.Items.Add("─────────────────────────────────────");
            listBoxOutput.Items.Add("Проверка 4: Корректность хэша пароля");
            totalChecks++;
            
            int expectedHashLength = 64; // SHA256
            
            listBoxOutput.Items.Add($"  Условие: if (passwordHash.Length == {expectedHashLength})");
            
            if (record.PasswordHash.Length == expectedHashLength)
            {
                listBoxOutput.Items.Add($"  ✓ TRUE: {record.PasswordHash.Length} == {expectedHashLength}");
                listBoxOutput.Items.Add("  → Ветка IF: Хэш SHA256 корректен");
                passedChecks++;
            }
            else
            {
                listBoxOutput.Items.Add($"  ✗ FALSE: {record.PasswordHash.Length} != {expectedHashLength}");
                listBoxOutput.Items.Add("  → Ветка ELSE: Ошибка хэширования");
            }
            listBoxOutput.Items.Add("");

            // ===== ПРОВЕРКА 5: Проверка логина на спецсимволы =====
            listBoxOutput.Items.Add("─────────────────────────────────────");
            listBoxOutput.Items.Add("Проверка 5: Логин без спецсимволов");
            totalChecks++;
            
            bool hasSpecialChars = record.Login.Contains("@") || record.Login.Contains("#") || 
                                record.Login.Contains("$") || record.Login.Contains("%");
            
            listBoxOutput.Items.Add("  Условие: if (!login.Contains спецсимволы)");
            
            if (!hasSpecialChars)
            {
                listBoxOutput.Items.Add("  ✓ TRUE: Логин без спецсимволов");
                listBoxOutput.Items.Add("  → Ветка IF: Логин безопасен");
                passedChecks++;
            }
            else
            {
                listBoxOutput.Items.Add("  ✗ FALSE: Логин содержит спецсимволы");
                listBoxOutput.Items.Add("  → Ветка ELSE: Логин небезопасен");
            }
            listBoxOutput.Items.Add("");

            // ===== ИТОГОВАЯ СТАТИСТИКА =====
            listBoxOutput.Items.Add("═════════════════════════════════════");
            listBoxOutput.Items.Add("ИТОГОВАЯ СТАТИСТИКА:");
            listBoxOutput.Items.Add($"  Всего проверок: {totalChecks}");
            listBoxOutput.Items.Add($"  Пройдено: {passedChecks}");
            listBoxOutput.Items.Add($"  Не пройдено: {totalChecks - passedChecks}");
            
            double successRate = (double)passedChecks / totalChecks * 100;
            listBoxOutput.Items.Add($"  Процент успеха: {successRate:F1}%");
            listBoxOutput.Items.Add("");

            // Итоговая оценка
            string verdict;
            if (successRate == 100)
            {
                verdict = "ОТЛИЧНО - Все проверки пройдены!";
            }
            else if (successRate >= 80)
            {
                verdict = "ХОРОШО - Большинство проверок пройдено";
            }
            else if (successRate >= 60)
            {
                verdict = "УДОВЛЕТВОРИТЕЛЬНО - Есть проблемы";
            }
            else
            {
                verdict = "ПЛОХО - Запись требует исправления";
            }
            
            listBoxOutput.Items.Add($"Вердикт: {verdict}");
            listBoxOutput.Items.Add("═════════════════════════════════════");

            // Обновляем label
            labelConditionResult.Text = $"Анализ завершён: {passedChecks}/{totalChecks} проверок пройдено ({successRate:F1}%)";
            labelConditionResult.ForeColor = successRate >= 80 ? System.Drawing.Color.Green : 
                                            successRate >= 60 ? System.Drawing.Color.Orange : 
                                            System.Drawing.Color.Red;
            labelConditionResult.Visible = true;
        }

        // ---------- Открытие формы низкоуровневых функций ----------
        private void buttonOpenLowLevel_Click(object sender, EventArgs e)
        {
            Form2 lowLevelForm = new Form2();
            lowLevelForm.ShowDialog();
        }
    }

    // ---------- Вспомогательные классы ----------

    // Класс для хранения записи о доступе
    [Serializable]
    public class AccessRecord
    {
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
    }

    // Низкоуровневая функция
    public static class LowLevelMath
    {
        public static int SafeMultiply(int a, int b)
        {
            // Явная проверка переполнения БЕЗ checked
            // if-else для всех случаев (демонстрация конструкции варианта 9)
            
            // Случай 1: оба положительные
            if (a > 0 && b > 0)
            {
                if (a > int.MaxValue / b)
                    throw new OverflowException("Переполнение: положительное * положительное");
            }
            // Случай 2: первое положительное, второе отрицательное
            else if (a > 0 && b < 0)
            {
                if (b < int.MinValue / a)
                    throw new OverflowException("Переполнение: положительное * отрицательное");
            }
            // Случай 3: первое отрицательное, второе положительное
            else if (a < 0 && b > 0)
            {
                if (a < int.MinValue / b)
                    throw new OverflowException("Переполнение: отрицательное * положительное");
            }
            // Случай 4: оба отрицательные
            else if (a < 0 && b < 0)
            {
                if (a < int.MaxValue / b)
                    throw new OverflowException("Переполнение: отрицательное * отрицательное");
            }
            else
            {
                // Случай 5: один из множителей = 0 (нет переполнения)
            }

            return a * b;
        }
    }

    // Анализатор условий для записей доступа
    public static class ConditionalAnalyzer
    {
        // Проверка длины логина
        public static string AnalyzeLoginLength(string login, int minLength = 5)
        {
            if (login.Length >= minLength)
            {
                return $"Условие TRUE: длина логина ({login.Length}) >= {minLength} → Логин валиден";
            }
            else
            {
                return $"Условие FALSE: длина логина ({login.Length}) < {minLength} → Логин слишком короткий";
            }
        }

        // Проверка email на наличие @
        public static string AnalyzeEmail(string email)
        {
            if (email.Contains("@"))
            {
                return $"Условие TRUE: email содержит '@' → Email валиден";
            }
            else
            {
                return $"Условие FALSE: email не содержит '@' → Email невалиден";
            }
        }

        // Проверка корректности хэша пароля (SHA256 = 64 символа)
        public static string AnalyzePasswordHash(string passwordHash)
        {
            if (passwordHash.Length == 64)
            {
                return $"Условие TRUE: длина хэша ({passwordHash.Length}) == 64 → Хэш корректен";
            }
            else
            {
                return $"Условие FALSE: длина хэша ({passwordHash.Length}) != 64 → Ошибка хэширования";
            }
        }

        // Общий метод для числовых проверок (для демонстрации)
        public static string AnalyzeCondition(int value, int threshold)
        {
            if (value > threshold)
            {
                return $"Условие TRUE: {value} > {threshold} → Выполнится ветка IF";
            }
            else
            {
                return $"Условие FALSE: {value} <= {threshold} → Выполнится ветка ELSE";
            }
        }
    }
}