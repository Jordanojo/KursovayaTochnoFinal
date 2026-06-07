using System;
using System.Collections.Generic;
using System.Text;

namespace KursovayaTochnoFinal
{
    public class ФруктовыйКвас : Квас
    {
        public ФруктовыйКвас()
        {
            Вид = "Фруктовый";
        }

        public override string Описание()
        {
            return $"{Размер} - Фруктовый квас с {Ингредиент}, добавки: {Добавки}";
        }

        public override string Совет()
        {
            if (Ингредиент == "Яблоки") return "Яблочный квас - освежающий!";
            if (Ингредиент == "Груши") return "Грушевый квас - сладкий!";
            return "Лимонный квас - бодрит!";
        }

        public override int Крепость()
        {
            if (Ингредиент == "Яблоки") return 3;
            if (Ингредиент == "Груши") return 2;
            return 4;
        }
    }
}
