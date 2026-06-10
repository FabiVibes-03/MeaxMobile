using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using MeaxMobile.Models.Produccion;
using SkiaSharp;
using System.Collections.Generic;
using System.ComponentModel;

namespace MeaxMobile.Presentation.ViewModels.Produccion
{
    public class PPHGraficasViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // ── Series gráfica PPH por hora ───────────────────────────────
        private IEnumerable<ISeries> _seriesPPH = new List<ISeries>();
        public IEnumerable<ISeries> SeriesPPH
        {
            get => _seriesPPH;
            set { _seriesPPH = value; Notify(nameof(SeriesPPH)); }
        }

        // ── Series gráfica acumulado ──────────────────────────────────
        private IEnumerable<ISeries> _seriesAcumulado = new List<ISeries>();
        public IEnumerable<ISeries> SeriesAcumulado
        {
            get => _seriesAcumulado;
            set { _seriesAcumulado = value; Notify(nameof(SeriesAcumulado)); }
        }

        // ── Ejes ──────────────────────────────────────────────────────
        public IEnumerable<Axis> EjeXPPH { get; set; } = new List<Axis>();
        public IEnumerable<Axis> EjeYPPH { get; set; } = new List<Axis>();
        public IEnumerable<Axis> EjeXAcumulado { get; set; } = new List<Axis>();
        public IEnumerable<Axis> EjeYAcumulado { get; set; } = new List<Axis>();

        public void CargarDatos(PPHGraficasModel datos)
        {
            // ── Ejes X compartidos (horas) ────────────────────────────
            var etiquetas = datos.Horas.ToArray();

            var ejeX = new Axis
            {
                Labels = etiquetas,
                Name = "Hora_meax",
                NamePaint = new SolidColorPaint(SKColors.Gray),
                LabelsPaint = new SolidColorPaint(SKColors.Gray),
                TextSize = 10
            };

            EjeXPPH = new[] { ejeX };
            EjeXAcumulado = new[] { ejeX };
            EjeYPPH = new[] { new Axis { LabelsPaint = new SolidColorPaint(SKColors.Gray) } };
            EjeYAcumulado = new[] { new Axis { LabelsPaint = new SolidColorPaint(SKColors.Gray) } };

            // ── Serie PPH Real (barras azules) ────────────────────────
            SeriesPPH = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name   = "PPH Real",
                    Values = datos.PPHRealPorHora,
                    Fill   = new SolidColorPaint(SKColor.Parse("#1A6EBA")),
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                    DataLabelsSize  = 10,
                    DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                },
                new LineSeries<double>
                {
                    Name   = "PPH Ideal",
                    Values = datos.PPHIdealPorHora,
                    Stroke = new SolidColorPaint(SKColors.Green) { StrokeThickness = 2 },
                    GeometrySize  = 0,
                    Fill   = null
                },
                new LineSeries<double>
                {
                    Name   = "Piezas justificadas",
                    Values = datos.PiezasJustificadas,
                    Stroke = new SolidColorPaint(SKColors.Red) { StrokeThickness = 2 },
                    GeometrySize = 0,
                    Fill   = null
                }
            };

            // ── Serie Acumulado ───────────────────────────────────────
            SeriesAcumulado = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name   = "PPH Ideal",
                    Values = datos.PPHIdealAcumulado,
                    Stroke = new SolidColorPaint(SKColors.Green) { StrokeThickness = 2 },
                    GeometrySize = 4,
                    Fill   = null,
                    DataLabelsPaint   = new SolidColorPaint(SKColors.DarkGreen),
                    DataLabelsSize    = 9,
                    DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                },
                new LineSeries<double>
                {
                    Name   = "PPH Real",
                    Values = datos.PPHRealAcumulado,
                    Stroke = new SolidColorPaint(SKColor.Parse("#1A6EBA")) { StrokeThickness = 2 },
                    GeometrySize = 4,
                    Fill   = null
                }
            };

            Notify(nameof(EjeXPPH));
            Notify(nameof(EjeYPPH));
            Notify(nameof(EjeXAcumulado));
            Notify(nameof(EjeYAcumulado));
        }

        private void Notify(string prop)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}