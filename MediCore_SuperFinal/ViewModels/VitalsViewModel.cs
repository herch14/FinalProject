using System;
using System.Collections.Generic;
using MediCore_SuperFinal.Models;

namespace MediCore_SuperFinal.ViewModels
{
    public class VitalsViewModel
    {
        public Patient Patient { get; set; }
        public VitalRecord NewRecord { get; set; }
        public List<VitalRecord> Records { get; set; }
    }
}
