using System;
using System.Collections.Generic;
using System.Text;
using FluentMigrator;
using Nop.Core.Domain.Catalog;

namespace Nop.Data.Migrations
{
    [NopMigration("2020/07/26 20:04:00", "Product. Add cookoncept custom properties")]
    public class AddCookonceptProductProperties : AutoReversingMigration
    {
        /// <summary>Collect the UP migration expressions</summary>
        public override void Up()
        {
            Create.Column(nameof(Product.Pictograms))
            .OnTable(nameof(Product))
            .AsString(100)
            .Nullable();

            Create.Column(nameof(Product.DefaultUnit))
            .OnTable(nameof(Product))
            .AsString(10)
            .Nullable();

            Create.Column(nameof(Product.PiecesPerDefaultUnit))
            .OnTable(nameof(Product))
            .AsDecimal()
            .Nullable();
        }
    }
}
