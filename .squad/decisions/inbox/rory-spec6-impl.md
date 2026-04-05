# Rory — Spec #6 Implementation Notes

- Item.ImageId is implemented as a nullable Guid without an FK constraint or navigation property.
- Deferred the FK until spec #17 (StoredImage) lands to avoid a hard dependency while still enabling ItemService.SetItemImageAsync.
