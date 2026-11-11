Feature: Login

Scenario: Verify successful login
	Given User launches the application
	When User enters valid credentials
	Then User should land on dashboard page