using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Player_Danilova
{
    public class Playlist
    {  public string PlaylistName { get; set; } = "";
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public List<string> Tracks { get; set; } = new List<string>();
        public override string ToString()
        {
            return PlaylistName;
        }
    }
}
