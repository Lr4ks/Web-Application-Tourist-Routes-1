using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using diplom.Server.Models;

namespace diplomServer.Models
{
    public class Edge
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EdgeId { get; set; }

        [ForeignKey(nameof(FromPoint))]
        public int FromPointId { get; set; }

        [ForeignKey(nameof(ToPoint))]
        public int ToPointId { get; set; }

        public Point FromPoint { get; set; }
        public Point ToPoint { get; set; }
        public Weight Weight { get; set; }
 
    }
}
