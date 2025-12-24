using LeastSquares.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LeastSquares.Services
{
    public static class LeastSquaresSolver
    {
        public static (double a0, double a1) SolveLinear(List<DataPoint> points)
        {
            int n = points.Count;
            if (n < 2)
                throw new InvalidOperationException("Недостаточно точек для аппроксимации");

            double sumX = points.Sum(p => p.X);
            double sumY = points.Sum(p => p.Y);
            double sumX2 = points.Sum(p => p.X * p.X);
            double sumXY = points.Sum(p => p.X * p.Y);

            double denominator = n * sumX2 - sumX * sumX;
            if (Math.Abs(denominator) < 1e-10)
                throw new InvalidOperationException("Невозможно вычислить коэффициенты");

            double a1 = (n * sumXY - sumX * sumY) / denominator;
            double a0 = (sumY - a1 * sumX) / n;

            return (a0, a1);
        }

        public static (double a0, double a1, double a2) SolveQuadratic(List<DataPoint> points)
        {
            int n = points.Count;
            if (n < 3)
                throw new InvalidOperationException("Недостаточно точек для аппроксимации");

            double Sx = points.Sum(p => p.X);
            double Sx2 = points.Sum(p => p.X * p.X);
            double Sx3 = points.Sum(p => Math.Pow(p.X, 3));
            double Sx4 = points.Sum(p => Math.Pow(p.X, 4));

            double Sy = points.Sum(p => p.Y);
            double Sxy = points.Sum(p => p.X * p.Y);
            double Sx2y = points.Sum(p => p.X * p.X * p.Y);

            double[,] A =
            {
                { n,  Sx,  Sx2 },
                { Sx, Sx2, Sx3 },
                { Sx2, Sx3, Sx4 }
            };

            double[] B = { Sy, Sxy, Sx2y };

            return SolveSystem(A, B);
        }

        private static (double, double, double) SolveSystem(double[,] A, double[] B)
        {
            double detA =
                A[0, 0] * (A[1, 1] * A[2, 2] - A[1, 2] * A[2, 1]) -
                A[0, 1] * (A[1, 0] * A[2, 2] - A[1, 2] * A[2, 0]) +
                A[0, 2] * (A[1, 0] * A[2, 1] - A[1, 1] * A[2, 0]);

            if (Math.Abs(detA) < 1e-10)
                throw new InvalidOperationException("Система не имеет решения");

            double detA0 =
                B[0] * (A[1, 1] * A[2, 2] - A[1, 2] * A[2, 1]) -
                A[0, 1] * (B[1] * A[2, 2] - A[1, 2] * B[2]) +
                A[0, 2] * (B[1] * A[2, 1] - A[1, 1] * B[2]);

            double detA1 =
                A[0, 0] * (B[1] * A[2, 2] - A[1, 2] * B[2]) -
                B[0] * (A[1, 0] * A[2, 2] - A[1, 2] * A[2, 0]) +
                A[0, 2] * (A[1, 0] * B[2] - B[1] * A[2, 0]);

            double detA2 =
                A[0, 0] * (A[1, 1] * B[2] - B[1] * A[2, 1]) -
                A[0, 1] * (A[1, 0] * B[2] - B[1] * A[2, 0]) +
                B[0] * (A[1, 0] * A[2, 1] - A[1, 1] * A[2, 0]);

            return (detA0 / detA, detA1 / detA, detA2 / detA);
        }
    }
}
