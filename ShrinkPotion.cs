using System;
using Server;
using Server.Mobiles;
using Server.Targeting;
using Server.Items;

namespace Server.Custom
{
    public class ShrinkPotion : Item
    {
        [Constructable]
        public ShrinkPotion() : base(0xF09)
        {
            Name = "Shrink Potion";
            Hue = 0x480;
            Weight = 1.0;
            Stackable = true;
        }

        public ShrinkPotion(Serial serial) : base(serial) { }

        public override void OnDoubleClick(Mobile from)
        {
            if (!IsChildOf(from.Backpack))
            {
                from.SendMessage("The potion must be in your backpack to be used.");
                return;
            }

            from.SendMessage("Which pet do you want to shrink?");
            from.Target = new ShrinkTarget(this);
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }

        private class ShrinkTarget : Target
        {
            private ShrinkPotion m_Potion;

            public ShrinkTarget(ShrinkPotion potion) : base(8, false, TargetFlags.None)
            {
                m_Potion = potion;
            }

            protected override void OnTarget(Mobile from, object targeted)
            {
                if (m_Potion.Deleted) return;

                if (targeted is BaseCreature)
                {
                    BaseCreature pet = (BaseCreature)targeted;

                    if (pet.ControlMaster != from || !pet.Controlled)
                    {
                        from.SendMessage("You can only shrink your own pets!");
                    }
                    else if (pet.Summoned)
                    {
                        from.SendMessage("You cannot shrink a summoned creature.");
                    }
                    else if (pet.Combatant != null && pet.InRange(pet.Combatant, 12) && pet.Combatant.Alive)
                    {
                        from.SendMessage("Your pet is in combat, get it to safety first!");
                    }
                    else
                    {
                        ShrunkenPet shrunken = new ShrunkenPet(pet);
                        from.Backpack.DropItem(shrunken);

                        pet.ControlTarget = null;
                        pet.ControlOrder = OrderType.Stay;
                        pet.Internalize();

                        pet.Controlled = true;
                        pet.ControlMaster = null;
                        pet.IsStabled = true;
                        pet.IsBonded = false;

                        from.SendMessage("You have shrunk your pet. It is ready to be traded!");

                        if (m_Potion.Amount > 1)
                        {
                            m_Potion.Amount--;
                        }
                        else
                        {
                            m_Potion.Delete();
                        }
                    }
                }
                else
                {
                    from.SendMessage("This is not a valid pet.");
                }
            }
        }
    }

    public class ShrunkenPet : Item
    {
        private BaseCreature m_Pet;

        [CommandProperty(AccessLevel.GameMaster)]
        public BaseCreature Pet { get { return m_Pet; } }

        public ShrunkenPet(BaseCreature pet) : base(0x2120)
        {
            m_Pet = pet;
            Name = (pet.Name != null ? pet.Name : "a pet") + " [Shrunken]";
            Weight = 2.0;
            Hue = pet.Hue;
        }

        public ShrunkenPet(Serial serial) : base(serial) { }

        public override void OnDoubleClick(Mobile from)
        {
            if (!IsChildOf(from.Backpack))
            {
                from.SendMessage("The statuette must be in your backpack to be used.");
                return;
            }

            if (m_Pet == null || m_Pet.Deleted)
            {
                from.SendMessage("The pet linked to this statuette no longer exists.");
                this.Delete();
                return;
            }

            if (from.Followers + m_Pet.ControlSlots > from.FollowersMax)
            {
                from.SendMessage("You do not have enough pet slots to release it.");
                return;
            }

            m_Pet.IsStabled = false;
            m_Pet.Controlled = true;
            m_Pet.SetControlMaster(from);

            m_Pet.MoveToWorld(from.Location, from.Map);
            m_Pet.ControlTarget = from;
            m_Pet.ControlOrder = OrderType.Follow;

            from.SendMessage("You have released this pet, it now belongs to you!");
            this.Delete();
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
            writer.Write(m_Pet);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_Pet = (BaseCreature)reader.ReadMobile();
        }
    }
}