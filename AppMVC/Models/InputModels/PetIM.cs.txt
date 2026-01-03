using System;
using Models.DTO;
using Models.Interfaces;

namespace AppMVC.Models
{
    public class PetIM : IPet
    {
        public Guid PetId { get; set; }
        public AnimalKind Kind { get; set; }
        public AnimalMood Mood { get; set; }
        public string Name { get; set; }
        public IFriend Friend { get; set; }

        // Needed for adding
        public Guid FriendId { get; set; }

        public PetIM() { }

        public PetIM(IPet pet)
        {
            if (pet == null) return;
            PetId = pet.PetId;
            Kind = pet.Kind;
            Mood = pet.Mood;
            Name = pet.Name;
            FriendId = pet.Friend?.FriendId ?? Guid.Empty;
        }

        public void EnsureValidity()
        {
            new PetCUdto
            {
                PetId = PetId,
                FriendId = FriendId,
                Kind = Kind,
                Mood = Mood,
                Name = Name
            }.EnsureValidity();
        }

        public PetCUdto ToDTO()
        {
            return new PetCUdto
            {
                PetId = PetId,
                FriendId = FriendId,
                Kind = Kind,
                Mood = Mood,
                Name = Name
            };
        }
    }
}
