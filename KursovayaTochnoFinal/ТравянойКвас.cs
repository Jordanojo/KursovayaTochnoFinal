using System;
using System.Collections.Generic;
using System.Text;

namespace KursovayaTochnoFinal
{
    public class ТравянойКвас : Квас
    {
        public ТравянойКвас()
        {
            Вид = "Травяной";
        }

        public override string Описание()
        {
            return $"{Размер} - Травяной квас с {Ингредиент}, добавки: {Добавки}";
        }

        public override string Совет()
        {
            if (Ингредиент == "Мята") return "Мятный квас - прохлада!";
            if (Ингредиент == "Зверобой") return "Зверобой - полезно!";
            return "Чабрец - ароматно!";
        }

        public override int Крепость()
        {
            if (Ингредиент == "Мята") return 2;
            if (Ингредиент == "Зверобой") return 3;
            return 4;
        }
    }
}
