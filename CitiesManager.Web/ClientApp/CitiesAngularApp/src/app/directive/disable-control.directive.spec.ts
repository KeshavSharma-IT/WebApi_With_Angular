import { DisableControlDirective } from './disable-control.directive';
import { FormControl, NgControl } from '@angular/forms';

describe('DisableControlDirective', () => {
  it('should create an instance', () => {
    const ngControlMock = { control: new FormControl(null) } as unknown as NgControl;
    const directive = new DisableControlDirective(ngControlMock);
    expect(directive).toBeTruthy();
  });
});
