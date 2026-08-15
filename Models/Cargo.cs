using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SpaceCargoSimulator.services;
using Zephir.Services;

namespace Zephir.Models
{
    public class Cargo
    {
        public int MaxCapacity
        {
            get; private set;
        } = 100;

        public List<Item> Items
        {
            get; set;
        } = new List<Item>();

        public Cargo(int MaxCapacity = 100, List<Item>? Items = null)
        {
            this.MaxCapacity = MaxCapacity;
            this.Items = Items ?? new List<Item>();
        }
    }
}