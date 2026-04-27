namespace GigHub.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class AddPresaleToGig : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Gigs", "HasPresale", c => c.Boolean(nullable: false, defaultValue: false));
            AddColumn("dbo.Gigs", "PresalePrice", c => c.Decimal(nullable: true, precision: 18, scale: 2));
            AddColumn("dbo.Gigs", "PresaleStart", c => c.DateTime(nullable: true));
            AddColumn("dbo.Gigs", "PresaleEnd", c => c.DateTime(nullable: true));
        }

        public override void Down()
        {
            DropColumn("dbo.Gigs", "PresaleEnd");
            DropColumn("dbo.Gigs", "PresaleStart");
            DropColumn("dbo.Gigs", "PresalePrice");
            DropColumn("dbo.Gigs", "HasPresale");
        }
    }
}
