using EditorDatabase.Serializable;

namespace EditorDatabase.DataModel
{
    public class WeaponSlot
    {

        public static WeaponSlot Create(WeaponSlotSerializable serializable, Database database)
        {
            if (serializable == null)
            {
                return WeaponSlot.DefaultValue;
            }
            return new WeaponSlot(serializable, database);
        }


        public WeaponSlot()
        {
        }


        private WeaponSlot(WeaponSlotSerializable serializable, Database database)
        {
            Letter = string.IsNullOrEmpty(serializable.Letter) ? '\0' : serializable.Letter[0];
            Name = serializable.Name;
            Icon = serializable.Icon;
        }


        public WeaponSlotSerializable Serialize()
        {
            return new WeaponSlotSerializable
            {
                Letter = (Letter == '\0') ? string.Empty : Letter.ToString(),
                Name = Name,
                Icon = Icon
            };
        }




        public static WeaponSlot DefaultValue { get; private set; }


        public char Letter;


        public string Name;


        public string Icon;
    }
}
