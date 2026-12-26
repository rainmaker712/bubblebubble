import AppKit
let dir=CommandLine.arguments[1]
let art="Assets/BubbleBubble/Resources/Snow/Rainbow/"
let cat=NSImage(contentsOfFile:art+"kitty.png")!
let heart=NSImage(contentsOfFile:art+"heart.png")!
for size in [16,32,128,256,512]{
 for scale in 1...2 {
  let side=CGFloat(size*scale)
  let rep=NSBitmapImageRep(bitmapDataPlanes:nil,pixelsWide:Int(side),pixelsHigh:Int(side),bitsPerSample:8,samplesPerPixel:4,hasAlpha:true,isPlanar:false,colorSpaceName:.deviceRGB,bytesPerRow:0,bitsPerPixel:0)!
  NSGraphicsContext.saveGraphicsState()
  NSGraphicsContext.current=NSGraphicsContext(bitmapImageRep:rep)
  let tx=NSAffineTransform();tx.scale(by:side/1024);tx.concat()
  let tile=NSBezierPath(roundedRect:NSRect(x:65,y:65,width:894,height:894),xRadius:201,yRadius:201)
  NSGradient(starting:NSColor(calibratedRed:1,green:0.79,blue:0.62,alpha:1),ending:NSColor(calibratedRed:1,green:0.56,blue:0.70,alpha:1))!.draw(in:tile,angle:85)
  NSColor(calibratedRed:0.21,green:0.14,blue:0.32,alpha:1).setStroke()
  tile.lineWidth=23;tile.stroke()
  cat.draw(in:NSRect(x:119,y:152,width:785,height:665))
  heart.draw(in:NSRect(x:673,y:707,width:178,height:153))
  NSGraphicsContext.restoreGraphicsState()
  let file="icon_\(size)x\(size)"+(scale==2 ? "@2x":"")+".png"
  try rep.representation(using:.png,properties:[:])!.write(to:URL(fileURLWithPath:dir+"/"+file))
 }
}
