using System;
using System.Collections.Generic;
using System.Text;

namespace KursovayaTochnoFinal
{
    public class ХлебныйКвас : Квас
    {
        public ХлебныйКвас()
        {
            Вид = "Хлебный";
        }

        public override string Описание()
        {
            return $"{Размер} - Хлебный квас из {Ингредиент}, добавки: {Добавки}";
        }

        public override string Совет()
        {
            if (Ингредиент == "Рожь") return "Ржаной квас - самый насыщенный!";
            if (Ингредиент == "Ячмень") return "Ячменный квас - классика!";
            return "Пшённый квас - мягкий и нежный!";
        }

        public override int Крепость()
        {
            if (Ингредиент == "Рожь") return 8;
            if (Ингредиент == "Ячмень") return 6;
            return 4;
        }
    }
}
