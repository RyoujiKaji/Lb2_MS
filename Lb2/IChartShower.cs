namespace Lb2
{
    public interface IChartShower
    {
        void OnNewDataReceived(object sender, CalculationEventArgs e);
    }

    public class CalculationEventArgs(double t, double[] x) : EventArgs
    {
        public double T { get; } = t; public double[] X { get; } = x;
    }
}
