using System.IO;
using System;
using System.Reflection;
using System.Windows.Forms;

namespace Lab4_Variant9
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void buttonCallFunc_Click(object sender, EventArgs e)
        {
            try
            {
                // Загружаем сборку AsmFunct.dll
                string dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AsmFunct.dll");
                Assembly asm = Assembly.LoadFrom(dllPath);
                
                // Получаем тип класса Func
                Type myType = asm.GetType("AsmFunct.Func", true);

                // Создаём экземпляр класса
                object obj = Activator.CreateInstance(myType);
                
                // Получаем метод MultiplyChecked
                MethodInfo method = myType.GetMethod("MultiplyChecked");
                
                // Парсим входные данные
                int a = int.Parse(textBoxNum1.Text);
                int b = int.Parse(textBoxNum2.Text);
                
                // Вызываем метод через рефлексию
                object result = method.Invoke(obj, new object[] { a, b });

                // Отображаем результат
                textBoxResult.Text = result.ToString();
                
                // Отображаем ассемблерный код
                labelCode.Text = $"mov eax, [esp+4]    ; eax = {a}\n" +
                                 $"imul eax, [esp+8]  ; eax = eax * {b}\n" +
                                 $"jo overflow        ; проверка переполнения\n" +
                                 $"ret 8              ; return eax = {result}";
            }
            catch (TargetInvocationException ex)
            {
                // Извлекаем внутреннее исключение (OverflowException)
                if (ex.InnerException is OverflowException)
                {
                    textBoxResult.Text = "OVERFLOW";
                    MessageBox.Show("Ошибка: переполнение при умножении!\n" + 
                                    ex.InnerException.Message, 
                                    "Переполнение", 
                                    MessageBoxButtons.OK, 
                                    MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Ошибка при вызове низкоуровневой функции:\n" + 
                                    ex.InnerException?.Message ?? ex.Message);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректные целые числа!", 
                                "Ошибка ввода", 
                                MessageBoxButtons.OK, 
                                MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при вызове низкоуровневой функции:\n" + ex.Message,
                                "Ошибка",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}