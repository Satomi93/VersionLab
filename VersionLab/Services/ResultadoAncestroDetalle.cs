using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VersionLab.Models;

namespace VersionLab.Services
{
    internal class ResultadoAncestroDetalle
    {
        public Commit Ancestro { get; set; }
        public Dictionary<string, int> DistanciasA { get; set; }
        public Dictionary<string, int> DistanciasB { get; set; }
        public string TrazaExplicativa { get; set; }
    }
}
