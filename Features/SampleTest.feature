@sample-test
Feature: BStack demo shopping flow

  @sample-test
  Scenario: Add product to cart and verify
    Given I navigate to website
    When I add the first product to the cart
    Then I should see the same product in the cart
