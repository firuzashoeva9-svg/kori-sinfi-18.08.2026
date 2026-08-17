
using Domain;
using Infrastructure;

GroupService groupService = new GroupService();


Group group1 = new Group()
{
    Id = 1,
    Name = "C#",
    Description = "Top"
};

groupService.AddGroup(group1);


var allGroups = groupService.GetGroups();

foreach (var group in allGroups)
{
    System.Console.WriteLine($"{group.Id} {group.Name}");
    System.Console.WriteLine($"Description: {group.Description}");
}