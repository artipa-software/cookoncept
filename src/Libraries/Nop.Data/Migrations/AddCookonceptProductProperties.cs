using System;
using System.Collections.Generic;
using System.Text;
using FluentMigrator;
using Nop.Core.Domain.Blogs;

namespace Nop.Data.Migrations
{
    [NopMigration("2020/08/14 09:04:00", "BlogPost. Add cookoncept custom properties")]
    public class AddCookonceptBlogProperties : AutoReversingMigration
    {
        /// <summary>Collect the UP migration expressions</summary>
        public override void Up()
        {
            Create.Column(nameof(BlogPost.PictureId))
            .OnTable(nameof(BlogPost))
            .AsInt32()
            .Nullable();

            Create.Column(nameof(BlogPost.YoutubeId))
            .OnTable(nameof(BlogPost))
            .AsString(50)
            .Nullable();

        }
    }
}
