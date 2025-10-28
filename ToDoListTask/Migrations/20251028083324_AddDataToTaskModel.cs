using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToDoListTask.Migrations
{
    /// <inheritdoc />
    public partial class AddDataToTaskModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"insert into Tasks (Title, Description, DeadLine, FileName) values ('Morbi vestibulum, velit id pretium iaculis, diam erat fermentum justo, nec condimentum neque sapien placerat ante.', 'Curabitur convallis. Duis consequat dui nec nisi volutpat eleifend. Donec ut dolor. Morbi vel lectus in quam fringilla rhoncus.', '2022-12-22 19:29:09', '1.pdf');
                                    insert into Tasks (Title, Description, DeadLine, FileName) values ('Nulla justo.', 'Nulla tempus. Vivamus in felis eu sapien cursus vestibulum.', '2022-08-14 07:09:28', '2.jpg');
                                    insert into Tasks (Title, Description, DeadLine, FileName) values ('Duis ac nibh.', 'Quisque porta volutpat erat. Quisque erat eros, viverra eget, congue eget, semper rutrum, nulla. Nunc purus. Phasellus in felis.', '2022-11-29 08:43:58', '1.pdf');
                                    insert into Tasks (Title, Description, DeadLine, FileName) values ('Sed ante.', 'Morbi ut odio. Cras mi pede, malesuada in, imperdiet et, commodo vulputate, justo. In blandit ultrices enim. Lorem ipsum dolor sit amet, consectetuer adipiscing elit.', '2022-11-24 06:35:01', '2.jpg');
                                    insert into Tasks (Title, Description, DeadLine, FileName) values ('Pellentesque viverra pede ac diam.', 'Proin interdum mauris non ligula pellentesque ultrices. Phasellus id sapien in sapien iaculis congue. Vivamus metus arcu, adipiscing molestie, hendrerit at, vulputate vitae, nisl. Aenean lectus. Pellentesque eget nunc.', '2022-10-03 18:52:09', '1.pdf');
                                    insert into Tasks (Title, Description, DeadLine, FileName) values ('Suspendisse ornare consequat lectus.', 'Praesent lectus. Vestibulum quam sapien, varius ut, blandit non, interdum in, ante. Vestibulum ante ipsum primis in faucibus orci luctus et ultrices posuere cubilia Curae; Duis faucibus accumsan odio.', '2022-01-01 01:52:15', '2.jpg');
                                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Tasks");
        }
    }
}
