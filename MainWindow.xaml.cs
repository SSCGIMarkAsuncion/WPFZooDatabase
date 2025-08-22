using System.Data.Entity.Migrations;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfDatabase.Model;
using WpfDatabase.Models;

namespace WpfDatabase
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        struct MainWindowDataContext
        {
            public List<Zoo> Zoos { get; set; }
            public List<Animal> Animals { get; set; }
        }

        private async Task __AddDefaultAnimals(ZooContext ctx)
        {
            var animals = new List<Animal>()
                {
                    new Animal("Lion"),
                    new Animal("Elephant"),
                    new Animal("Giraffe"),
                    new Animal("Zebra"),
                    new Animal("Kangaroo"),
                    new Animal("Panda"),
                    new Animal("Penguin"),
                    new Animal("Crocodile"),
                    new Animal("Eagle")
                };
            ctx.Animals.AddRange(animals);
            await ctx.SaveChangesAsync();
        }

        private async void __LoadDatas()
        {
            using (var ctx = new ZooContext())
            {
                //await __AddDefaultAnimals(ctx);
                var zoos = ctx.Zoos.OrderBy(z => z.Location)
                    .ToList();
                var animals = ctx.Animals.OrderBy(x => x.Name)
                    .ToList();

                DataContext = new MainWindowDataContext()
                {
                    Zoos = zoos,
                    Animals = animals
                };
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            __LoadDatas();
        }

        private void LiZoo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Zoo? selected = (Zoo) LiZoo.SelectedValue;
            if (selected == null) return;
            try
            {
                using (ZooContext ctx = new ZooContext())
                {
                    var animals = selected.GetAnimals(ctx);
                    LiAnimalsInZoo.ItemsSource = animals;
                    foreach (var animal in animals)
                    {
                        Debug.WriteLine(animals.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                LiAnimalsInZoo.ItemsSource = null;
                MessageBox.Show("Something went wrong. Please try again");
            }
        }

        private void __ToggleAllButtons(bool isEnabled)
        {
            Button[] btns = [
                BtnAddToZoo,
                BtnAddZoo,
                BtnAnimal,
                BtnDeleteAnimal,
                BtnDeleteZoo,
                BtnRemoveAnimal,
                BtnUpdateAnimal,
                BtnUpdateZoo,
            ];
            foreach (var btn in btns)
            {
                btn.IsEnabled = isEnabled;
            }
        }

        private async void OnData(TransactionType type, Models.Table table)
        {
            ZooContext ctx = new ZooContext();
            string data = InpData.Text;
            switch (table)
            {
                case Models.Table.ZOOS:
                    switch (type)
                    {
                        case TransactionType.ADD:
                            ctx.Zoos.Add(new Zoo(data));
                            break;
                        case TransactionType.UPDATE:
                            Zoo? selectedZoo = (Zoo) LiZoo.SelectedValue;
                            if (selectedZoo == null) return;
                            selectedZoo.Location = data;
                            ctx.Zoos.AddOrUpdate(selectedZoo);
                            break;
                        case TransactionType.DELETE:
                            selectedZoo = (Zoo) LiZoo.SelectedValue;
                            if (selectedZoo == null) return;
                            ctx.Zoos.Attach(selectedZoo);
                            ctx.Zoos.Remove(selectedZoo);
                            break;
                    }
                    break;
                case Models.Table.ANIMALS:
                    switch (type)
                    {
                        case TransactionType.ADD:
                            ctx.Animals.Add(new Animal(data));
                            break;
                        case TransactionType.UPDATE:
                            Animal? selectedAnimal = (Animal) LiAnimals.SelectedValue;
                            if (selectedAnimal == null) return;
                            selectedAnimal.Name = data;
                            ctx.Animals.AddOrUpdate(selectedAnimal);
                            break;
                        case TransactionType.DELETE:
                            selectedAnimal = (Animal)LiAnimals.SelectedValue;
                            if (selectedAnimal == null) return;
                            ctx.Animals.Attach(selectedAnimal);
                            ctx.Animals.Remove(selectedAnimal);
                            break;
                    }
                    break;
            }
            await ctx.MOnSaveChanges(
                () => __ToggleAllButtons(false),
                () => __ToggleAllButtons(true)
            );
            __LoadDatas();
            InpData.Text = "";
        }

        private void OnAddZoo(object sender, RoutedEventArgs e)
        {
            OnData(TransactionType.ADD, Models.Table.ZOOS);
        }

        private void OnUpdateZoo(object sender, RoutedEventArgs e)
        {
            OnData(TransactionType.UPDATE, Models.Table.ZOOS);
        }

        private void OnAddAnimal(object sender, RoutedEventArgs e)
        {
            OnData(TransactionType.ADD, Models.Table.ANIMALS);
        }

        private void OnUpdateAnimal(object sender, RoutedEventArgs e)
        {
            OnData(TransactionType.UPDATE, Models.Table.ANIMALS);
        }

        private void OnDeleteAnimal(object sender, RoutedEventArgs e)
        {
            OnData(TransactionType.DELETE, Models.Table.ANIMALS);
        }

        private void OnDeleteZoo(object sender, RoutedEventArgs e)
        {
            OnData(TransactionType.DELETE, Models.Table.ZOOS);
        }

        private async void OnDeleteAnimalFromZoo(object sender, RoutedEventArgs e)
        {
            Zoo? selectedZoo = (Zoo)LiZoo.SelectedValue;
            Animal? selectedAnimal = (Animal) LiAnimalsInZoo.SelectedValue;
            if (selectedZoo == null || selectedAnimal == null)
            {
                MessageBox.Show("Cannot delete please select the zoo and associated animal");
                return;
            }

            __ToggleAllButtons(false);

            using (ZooContext ctx = new ZooContext())
            {
                await selectedZoo.RemoveAnimalAsync(ctx, selectedAnimal);
                LiAnimalsInZoo.ItemsSource = selectedZoo.GetAnimals(ctx);
            }

            __ToggleAllButtons(true);
        }

        private async void OnAddAnimalTooZoo(object sender, RoutedEventArgs e)
        {
            Zoo? selectedZoo = (Zoo)LiZoo.SelectedValue;
            Animal? selectedAnimal = (Animal) LiAnimals.SelectedValue;
            if (selectedZoo == null || selectedAnimal == null)
            {
                MessageBox.Show("Cannot add anything please select the zoo and animal");
                return;
            }

            __ToggleAllButtons(false);

            using (ZooContext ctx = new ZooContext())
            {
                await selectedZoo.AddAnimalAsync(ctx, selectedAnimal);
                LiAnimalsInZoo.ItemsSource = selectedZoo.GetAnimals(ctx);
            }
            __ToggleAllButtons(true);
        }
    }
}