using LeastSquares.Commands;
using LeastSquares.Services;
using LeastSquares.Commands;
using LeastSquares.Models;
using LeastSquares.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace LeastSquares.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<DataPoint> Points { get; } =
            new ObservableCollection<DataPoint>();

        public RelayCommand GenerateCommand { get; }
        public RelayCommand LinearCommand { get; }
        public RelayCommand QuadraticCommand { get; }
        public RelayCommand LoadExcelCommand { get; }

        public MainViewModel()
        {
            GenerateCommand = new RelayCommand(GenerateData);
            LinearCommand = new RelayCommand(SolveLinear);
            QuadraticCommand = new RelayCommand(SolveQuadratic);
            LoadExcelCommand = new RelayCommand(LoadExcel);

            // начальные данные
            GenerateData();
        }

        private void GenerateData()
        {
            Points.Clear();
            var rnd = new Random();

            for (int i = 0; i < 10; i++)
                Points.Add(new DataPoint
                {
                    X = i,
                    Y = 2 + 1.5 * i + rnd.NextDouble() - 0.5
                });
        }

        private void SolveLinear()
        {
            try
            {
                var (a0, a1) = LeastSquaresSolver.SolveLinear(Points.ToList());
                MessageBox.Show($"y = {a0:F3} + {a1:F3}x", "МНК (n = 1)");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SolveQuadratic()
        {
            try
            {
                var (a0, a1, a2) = LeastSquaresSolver.SolveQuadratic(Points.ToList());
                MessageBox.Show($"y = {a0:F3} + {a1:F3}x + {a2:F3}x²", "МНК (n = 2)");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadExcel()
        {
            MessageBox.Show("Загрузка Excel будет добавлена позже", "Информация");
        }
    }
}
