using System;
using System.Collections.Generic;
using System.Text;

namespace KursovayaTochnoFinal
{
    public class Квас
    {
        public string Размер { get; set; }
        public string Вид { get; set; }
        public string Ингредиент { get; set; }
        public string Добавки { get; set; }

        public virtual string Описание()
        {
            return $"{Размер}, {Вид}, {Ингредиент}, {Добавки}";
        }

        public virtual string Совет()
        {
            return "Обычный квас";
        }

        public virtual int Крепость()
        {
            return 5;
        }
    }
}
