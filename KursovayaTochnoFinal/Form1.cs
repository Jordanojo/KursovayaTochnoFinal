namespace KursovayaTochnoFinal
{
    public partial class Form1 : Form
    {
        Квас текущийКвас = null;
        int шаг = 1;

        public Form1()
        {
            InitializeComponent();

            // Скрываем чекбоксы при запуске
            checkBox1.Visible = false;
            checkBox2.Visible = false;
            checkBox3.Visible = false;
            listBox1.Visible = false;

            Шаг1();
        }

        void СкрытьРадио()
        {
            radioButton1.Visible = false;
            radioButton2.Visible = false;
            radioButton3.Visible = false;
            radioButton4.Visible = false;
        }

        void ДобавитьВИсторию()
        {
            listBox1.Visible = true;
            string запись = $"{DateTime.Now:HH:mm:ss} - {текущийКвас.Размер}, {текущийКвас.Вид} из {текущийКвас.Ингредиент}, крепость: {текущийКвас.Крепость()}/10";
            listBox1.Items.Insert(0, запись);
        }

        void Шаг1()
        {
            шаг = 1;
            Shag.Text = "ШАГ 1/4: ВЫБЕРИ РАЗМЕР";
            СкрытьРадио();

            radioButton1.Text = "5 литров"; radioButton1.Visible = true;
            radioButton2.Text = "2 литра"; radioButton2.Visible = true;
            radioButton3.Text = "Бочонок 10л"; radioButton3.Visible = true;
            radioButton4.Text = "Бочка 50л"; radioButton4.Visible = true;

            Vpered.Visible = true;
            Sozdat.Visible = false;
            Podskazka.Text = "Выбери размер";
        }

        void Шаг2()
        {
            шаг = 2;
            Shag.Text = "ШАГ 2/4: ВЫБЕРИ ВИД";
            СкрытьРадио();

            radioButton1.Text = "Хлебный"; radioButton1.Visible = true;
            radioButton2.Text = "Фруктовый"; radioButton2.Visible = true;
            radioButton3.Text = "Травяной"; radioButton3.Visible = true;

            Podskazka.Text = "Какой квас будем делать?";
        }

        void Шаг3()
        {
            шаг = 3;
            Shag.Text = "ШАГ 3/4: ВЫБЕРИ ИНГРЕДИЕНТ";
            СкрытьРадио();

            if (текущийКвас.Вид == "Хлебный")
            {
                radioButton1.Text = "Ячмень";
                radioButton2.Text = "Рожь";
                radioButton3.Text = "Пшено";
                Podskazka.Text = "Выбери зерно";
            }
            else if (текущийКвас.Вид == "Фруктовый")
            {
                radioButton1.Text = "Яблоки";
                radioButton2.Text = "Груши";
                radioButton3.Text = "Лимоны";
                Podskazka.Text = "Выбери фрукты";
            }
            else
            {
                radioButton1.Text = "Мята";
                radioButton2.Text = "Зверобой";
                radioButton3.Text = "Чабрец";
                Podskazka.Text = "Выбери травы";
            }

            radioButton1.Visible = true;
            radioButton2.Visible = true;
            radioButton3.Visible = true;
        }

        void Шаг4()
        {
            шаг = 4;
            Shag.Text = "ШАГ 4/4: ВЫБЕРИ ДОБАВКИ";
            СкрытьРадио();

            checkBox1.Visible = true;
            checkBox2.Visible = true;
            checkBox3.Visible = true;

            Vpered.Visible = false;
            Sozdat.Visible = true;
            Podskazka.Text = "Можно выбрать несколько добавок";
        }

        private void Vpered_Click(object sender, EventArgs e)
        {
            if (шаг == 1)
            {
                if (radioButton1.Checked) текущийКвас = new Квас();
                else if (radioButton2.Checked) текущийКвас = new Квас();
                else if (radioButton3.Checked) текущийКвас = new Квас();
                else if (radioButton4.Checked) текущийКвас = new Квас();
                else { MessageBox.Show("Выбери размер!"); return; }

                if (radioButton1.Checked) текущийКвас.Размер = radioButton1.Text;
                else if (radioButton2.Checked) текущийКвас.Размер = radioButton2.Text;
                else if (radioButton3.Checked) текущийКвас.Размер = radioButton3.Text;
                else текущийКвас.Размер = radioButton4.Text;

                Шаг2();
            }
            else if (шаг == 2)
            {
                if (radioButton1.Checked) текущийКвас = new ХлебныйКвас();
                else if (radioButton2.Checked) текущийКвас = new ФруктовыйКвас();
                else if (radioButton3.Checked) текущийКвас = new ТравянойКвас();
                else { MessageBox.Show("Выбери вид!"); return; }

                Шаг3();
            }
            else if (шаг == 3)
            {
                if (radioButton1.Checked) текущийКвас.Ингредиент = radioButton1.Text;
                else if (radioButton2.Checked) текущийКвас.Ингредиент = radioButton2.Text;
                else if (radioButton3.Checked) текущийКвас.Ингредиент = radioButton3.Text;
                else { MessageBox.Show("Выбери ингредиент!"); return; }

                Шаг4();
            }
        }

        private void Nazad_Click(object sender, EventArgs e)
        {
            if (шаг == 2) Шаг1();
            else if (шаг == 3) Шаг2();
            else if (шаг == 4) Шаг3();
        }

        private void Vihod_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Sozdat_Click(object sender, EventArgs e)
        {
            string добавки = "";
            if (checkBox1.Checked) добавки += checkBox1.Text + " ";
            if (checkBox2.Checked) добавки += checkBox2.Text + " ";
            if (checkBox3.Checked) добавки += checkBox3.Text + " ";
            if (добавки == "") добавки = "без добавок";

            текущийКвас.Добавки = добавки;

            // Добавляем в историю
            ДобавитьВИсторию();

            MessageBox.Show($"🍺 КВАС СОЗДАН!\n\n{текущийКвас.Размер} - {текущийКвас.Вид} из {текущийКвас.Ингредиент}\nДобавки: {текущийКвас.Добавки}\n\n{текущийКвас.Совет()}\nКрепость: {текущийКвас.Крепость()}/10");

            // Сбрасываем для нового кваса
            текущийКвас = null;
            Шаг1();
        }
    }

}