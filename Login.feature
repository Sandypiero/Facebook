Feature: Facebook Login
As a user
I want to login successfully

Scenario: Successful login with username and password
Given I navigate to Facebook login
When I enter email and password 
And I click Sign in
Then I should be navigated to dashboard