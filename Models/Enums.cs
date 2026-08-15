using System;

namespace Zephir.Models
{
    public enum Type
    {
        FOOD,
        FUEL,
        MINERALS,
        MEDICINE,
        EQUIPMENT
    }

    public enum UserAction
    {
        A, //Add - adding new CargoItem
        D, //Drop - dropping CarogItem by the id and amount
        Q //Quit - end app lifecicle
    }
}