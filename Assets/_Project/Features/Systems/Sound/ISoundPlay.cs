using System.Collections.Generic;
using _2.BUS.Models.Sound;
using UnityEngine;

namespace Assets.Scripts._2.BUS.Models.Interfaces
{
    public interface ISoundPlay
    {
        public List<SoundPlayCustomModel> SoundCustomList { get; set; }

        public void PlaySound(List<SoundPlayCustomModel> sounds, MonoBehaviour controller);
    }
}