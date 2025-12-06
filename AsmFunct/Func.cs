using System;
using System.Runtime.InteropServices;

namespace AsmFunct
{
    public class Func
    {
        [DllImport("kernel32.dll")]
        static extern bool VirtualProtect(IntPtr lpAddress, uint size, uint flNewProtect, out uint lpflOldProtect);
        
        delegate int asmdeleg(int a, int b);
        
        public int MultiplyChecked(int a, int b)
        {
            // Ассемблерный код для умножения с проверкой переполнения
            byte[] codeasm = { 
                0x8B, 0x44, 0x24, 0x04,           // mov eax, [esp+4]
                0x0F, 0xAF, 0x44, 0x24, 0x08,     // imul eax, [esp+8]
                0x70, 0x02,                       // jo +2 (пропустить ret если переполнение)
                0xC2, 0x08, 0x00,                 // ret 8
                0xB8, 0x00, 0x00, 0x00, 0x80,     // mov eax, 0x80000000 (индикатор переполнения)
                0xC2, 0x08, 0x00                  // ret 8
            };
            
            IntPtr adresasm = Marshal.AllocHGlobal(codeasm.Length);
            uint oldprotect;
            
            // Устанавливаем права на выполнение для области памяти
            VirtualProtect(adresasm, (uint)codeasm.Length, 0x40, out oldprotect);
            
            // Копируем машинный код в выделенную память
            Marshal.Copy(codeasm, 0, adresasm, codeasm.Length);
            
            // Создаём делегат, указывающий на наш код
            asmdeleg injectcall = (asmdeleg)Marshal.GetDelegateForFunctionPointer(adresasm, typeof(asmdeleg));
            
            // Вызываем функцию
            int result = injectcall(a, b);
            
            // Проверяем на переполнение
            if (result == int.MinValue && a != 0 && b != 0)
            {
                throw new OverflowException("Переполнение при умножении!");
            }
            
            return result;
        }
    }
}