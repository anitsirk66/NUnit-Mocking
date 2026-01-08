using RestaurantProject;

Chef chef1 = new Chef("Gordon Ramsay", "French", 15);
Restaurant restaurant = new Restaurant("La Cuisine", "French");
//restaurant.AssignChef(chef1);
Console.WriteLine(restaurant.DescribeRestaurant());
restaurant.PrepareDish("French");

restaurant.PrepareDish("Italian");
