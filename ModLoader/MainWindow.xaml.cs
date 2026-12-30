using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace ModLoader
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static string appdataLocation = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        public static string minecraftLocation = System.IO.Path.Combine(appdataLocation, ".minecraft");
        public static string modsLocation = System.IO.Path.Combine(minecraftLocation, "mods");
        public static string exeDir = AppContext.BaseDirectory;
        public static string potentialModsFolder = System.IO.Path.Combine(exeDir, "modok");

        public static string MainSelectedMod = "";
        //string configPath = System.IO.Path.Combine(AppContext.BaseDirectory, "config.json");

        public static List<string> loadedMods = new List<string>();
        public static List<string> avialableMods = new List<string>();

        public MainWindow()
        {
            InitializeComponent();

            this.Loaded += MainWindow_Loaded;

            modpacks_list.SelectionChanged += Modpacks_list_SelectionChanged;

            selected_modpack_mods_listbox.SelectionChanged += Selected_modpack_mods_listbox_SelectionChanged;

            Delete_Temps_Button.Click += Delete_Temps_Button_Click;
            Delete_Button.Click += Delete_Button_Click;
            Load_Button.Click += Load_Button_Click;

            addMods_Button.Click += AddMods_Button_Click;

            Add_Modpack.Click += Add_Modpack_Click;
        }

        private void Selected_modpack_mods_listbox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //ez vibecoded
            if ((selected_modpack_mods_listbox.SelectedItem is string selectedMod))
            {
                var msgValasz = MessageBox.Show("Are you sure you want to delete this mod?", "Are you sure?", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if(msgValasz == MessageBoxResult.Yes)
                {
                    try
                    {
                        File.Delete(System.IO.Path.Combine(System.IO.Path.Combine(potentialModsFolder, MainSelectedMod), selectedMod));
                    }
                    catch (Exception err)
                    {
                        MessageBox.Show(err.Message.ToString());
                        return;
                    }
                    }
                return;
            }
        }

        private void Add_Modpack_Click(object sender, RoutedEventArgs e)
        {

            //ugyan ugy vibecodeolt
            string modpackName = newModpackName.Text.Trim();

            if (string.IsNullOrWhiteSpace(modpackName))
            {
                MessageBox.Show("Please enter a modpack name!", "Empty Name", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (modpackName.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageBox.Show("Modpack name contains invalid characters!", "Invalid Name", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string newFolderPath = System.IO.Path.Combine(potentialModsFolder, modpackName);

            if (Directory.Exists(newFolderPath))
            {
                MessageBox.Show("A modpack with this name already exists!", "Already Exists", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Directory.CreateDirectory(newFolderPath);
            newModpackName.Clear();

            avialableMods = Directory.GetDirectories(potentialModsFolder).ToList();
            modpacks_list.ItemsSource = null;
            modpacks_list.ItemsSource = avialableMods.Select(x => System.IO.Path.GetFileName(x)).ToList();

        }

        private void AddMods_Button_Click(object sender, RoutedEventArgs e)
        {

            //ez vibecoded
            if (!(modpacks_list.SelectedItem is string selectedMod))
            {
                MessageBox.Show("Please select a modpack first!", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Select Mods to Add",
                Filter = "Minecraft Mods (*.jar)|*.jar",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                string targetModpackFolder = System.IO.Path.Combine(potentialModsFolder, selectedMod);
                Directory.CreateDirectory(targetModpackFolder);

                foreach (string sourceFile in openFileDialog.FileNames)
                {
                    string fileName = System.IO.Path.GetFileName(sourceFile);
                    string destFile = System.IO.Path.Combine(targetModpackFolder, fileName);

                    File.Copy(sourceFile, destFile, true);
                }

                MessageBox.Show($"Added {openFileDialog.FileNames.Length} mod(s) to {selectedMod}.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                Refresh();
            }
        }

        private void Delete_Button_Click(object sender, RoutedEventArgs e)
        {
            if (!(modpacks_list.SelectedItem is string selectedMod))
            {
                MessageBox.Show("Please select a modpack first!", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Do you really want to delete {selectedMod}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                string targetFolder = System.IO.Path.Combine(potentialModsFolder, selectedMod);

                try
                {
                    if (Directory.Exists(targetFolder))
                    {
                        Directory.Delete(targetFolder, true);
                    }

                    // Refresh avialableMods and the ListBox
                    avialableMods = Directory.GetDirectories(potentialModsFolder).ToList();
                    modpacks_list.ItemsSource = null;
                    modpacks_list.ItemsSource = avialableMods.Select(x => System.IO.Path.GetFileName(x)).ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Could not delete modpack:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Delete_Temps_Button_Click(object sender, RoutedEventArgs e)
        {
            if (!Directory.Exists(potentialModsFolder)) return;

            // Finds all folders inside 'modok' that contain "TEMP" (e.g., "2026-12-29_15-22-33#TEMP")
            string[] tempFolders = Directory.GetDirectories(potentialModsFolder, "*TEMP*");

            foreach (string folder in tempFolders)
            {
                try
                {
                    Directory.Delete(folder, true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Could not delete : {System.IO.Path.GetFileName(folder)}\n{ex.Message}");
                }
            }

            // Refresh avialableMods and the UI ListBox so the deleted folders disappear
            avialableMods = Directory.GetDirectories(potentialModsFolder).ToList();
            modpacks_list.ItemsSource = null;
            modpacks_list.ItemsSource = avialableMods.Select(x => System.IO.Path.GetFileName(x)).ToList();

        }

        private void Modpacks_list_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }
        public void Refresh(bool betoltottModokatIsE = false)
        {
            if (modpacks_list.SelectedItem is string selectedMod)
            {
                MainSelectedMod = selectedMod;
                string choppedSelectedMod = "";
                for (int i = 0; i < selectedMod.Split(' ').Length; i++)
                {
                    if (i != 0) choppedSelectedMod += selectedMod.Split(' ')[i];
                }
                selected_text.Text = $"Selected : {choppedSelectedMod}";
                version_text.Text = $"Version : {selectedMod.Split(' ')[0]}";



                //MessageBox.Show(selectedMod);
                string modpackFullName = System.IO.Path.Combine(potentialModsFolder, selectedMod);
                selected_modpack_mods_listbox.ItemsSource = null;

                List<string> asdasd = Directory.GetFiles(modpackFullName).ToList();
                List<string> asd22 = asdasd.Select(k => System.IO.Path.GetFileName(k)).ToList();
                selected_modpack_mods_listbox.ItemsSource = null;
                selected_modpack_mods_listbox.ItemsSource = asd22;
            }
            if (betoltottModokatIsE)
            {
                if (!Directory.Exists(potentialModsFolder))
                {
                    MessageBox.Show("NO MODOK FOLDER, PLEASE CREATE ONE");
                }
                else
                {
                    avialableMods = Directory.GetDirectories(potentialModsFolder).ToList();
                }

                List<string> asd = avialableMods.Select(x => System.IO.Path.GetFileName(x)).ToList();
                modpacks_list.ItemsSource = null;
                modpacks_list.ItemsSource = asd;

                //MessageBox.Show(modsLocation);
                loadedMods = Directory.GetFiles(modsLocation).ToList();
                List<string> asd2 = loadedMods.Select(k => System.IO.Path.GetFileName(k)).ToList();
                loaded_mods_list.ItemsSource = null;
                loaded_mods_list.ItemsSource = asd2;
            }
        }

        private void Load_Button_Click(object sender, RoutedEventArgs e)
        {
            
            

            string tempLocation = System.IO.Path.Combine(exeDir, "temp");
            if (Directory.Exists(tempLocation)) Directory.CreateDirectory(System.IO.Path.Combine(exeDir, "temp"));
            string tempMappaNev = $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}#TEMP";

            string sourceDir = modsLocation;
            string destDir = System.IO.Path.Combine(potentialModsFolder, tempMappaNev);

            //csekklja kell e egyaltalan tempet csinalni, ha nincs mod loadolva, akkor nem xd
            if (Directory.GetFiles(sourceDir).Length != 0) { 
                Directory.CreateDirectory(System.IO.Path.Combine(potentialModsFolder, tempMappaNev));
                //legeloszor a jelenlegi modokat temp mappaba helyezni
                Directory.CreateDirectory(destDir);
                foreach (string filePath in Directory.GetFiles(sourceDir))
                {
                    string fileName = System.IO.Path.GetFileName(filePath);
                    string destPath = System.IO.Path.Combine(destDir, fileName);

                    File.Move(filePath, destPath);
                }
            }


            //aztan bemasolja az actual modokat

            if (modpacks_list.SelectedItem is string selectedMod)
            {
                foreach (string filePath in Directory.GetFiles(System.IO.Path.Combine(potentialModsFolder, selectedMod)))
                {
                    string fileName = System.IO.Path.GetFileName(filePath);
                    File.Copy(filePath, System.IO.Path.Combine(modsLocation, fileName), true);
                }
            }

            Refresh(true);

        }


        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Refresh(true);
        }
    }
}
