# Microservice specs

The backlog for the three APIs and the storefront. `web` is the `EShopClaude.Web` project, built like a fourth service. The rules are in [WOW.md](../WOW.md), and new specs start from the [spec template](../templates/spec-template.md).

These specs replace steps 2.2, 3.1, 3.2, 3.3, 4.1, 4.2 and 5.1 to 5.4 of [PLAN.md](../PLAN.md). Use the branch names below, not the ones in those steps.

| Service | Spec | Branch | Status |
|---|---|---|---|
| catalog-api | [01: Product store](catalog-api/01-product-store.md) | `feature/catalog-api-01-product-store` | Done |
| catalog-api | [02: Seed products](catalog-api/02-seed-products.md) | `feature/catalog-api-02-seed-products` | Done |
| catalog-api | [03: List products](catalog-api/03-list-products.md) | `feature/catalog-api-03-list-products` | Done |
| catalog-api | [04: Get product](catalog-api/04-get-product.md) | `feature/catalog-api-04-get-product` | Done |
| ordering-api | [01: Order store](ordering-api/01-order-store.md) | `feature/ordering-api-01-order-store` | Done (0efb4e7b2f4d8edecebdb21e25ac0f8939e723a7) |
| ordering-api | [02: Create order](ordering-api/02-create-order.md) | `feature/ordering-api-02-create-order` | Done (d3ecbe8d7268481d60b782d16e8da4b77542ffe0) |
| ordering-api | [03: Get order](ordering-api/03-get-order.md) | `feature/ordering-api-03-get-order` | Done (077c29a355b96633a34b7c04e10a3edf62002bc2) |
| ordering-api | [04: List orders](ordering-api/04-list-orders.md) | `feature/ordering-api-04-list-orders` | Done (fb9fbbc841686605e459f8f0e77c3e86949b17d3) |
| basket-api | [01: Add item](basket-api/01-add-item.md) | `feature/basket-api-01-add-item` | Done (18695187954221b0be4a5e6c824e05e0bc7e5080) |
| basket-api | [02: Remove item](basket-api/02-remove-item.md) | `feature/basket-api-02-remove-item` | Done (85a05ca3e147ce3937251d4b07fa62ae1c904238) |
| basket-api | [03: View basket](basket-api/03-view-basket.md) | `feature/basket-api-03-view-basket` | Done (655d97b94765dd271167689f977c4e79196f20ab) |
| basket-api | [04: Checkout](basket-api/04-checkout.md) | `feature/basket-api-04-checkout` | Done (3f6da170519f1aec3d787357d1253104ff94cb76) |
| web | [01: List products](web/01-list-products.md) | `feature/web-01-list-products` | Done (1763673cdf176e9fbbd9e3d35656afaae943c70c) |
| web | [02: View cart](web/02-view-cart.md) | `feature/web-02-view-cart` | Done (3d0383a48fb2c54203bde846ceb0c53c3ab7ea50) |
| web | [03: Add to cart](web/03-add-to-cart.md) | `feature/web-03-add-to-cart` | Done (ea280b93eb4c7984197dea5a35499f34884b6cf2) |
| web | [04: Remove from cart](web/04-remove-from-cart.md) | `feature/web-04-remove-from-cart` | Done (474f9247b98e627fb63c94682eed9c5bb3643f69) |
| web | [05: View order](web/05-view-order.md) | `feature/web-05-view-order` | Done (97a0c903fb1e2bfff449dc2d56fdf414eca19eaa) |
| web | [06: Checkout](web/06-checkout.md) | `feature/web-06-checkout` | Done (c86e3322194b007052ae199f495d38a24ba3261d) |
| web | [07: List orders](web/07-list-orders.md) | `feature/web-07-list-orders` | Done (97e243c5f620868fd06eff95fae07596791ccef4) |
